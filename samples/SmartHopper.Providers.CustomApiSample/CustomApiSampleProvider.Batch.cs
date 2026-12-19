/*
 * SmartHopper Provider SDK
 * Copyright (c) 2024-2026 Marc Roca Musach + SmartHopper Community
 *
 * Licensed under the MIT License. See LICENSE in the repository root
 * for license information.
 */

using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using SmartHopper.ProviderSdk.AICall.Batch;
using SmartHopper.ProviderSdk.AICall.Core.Requests;
using SmartHopper.ProviderSdk.Diagnostics;

namespace SmartHopper.Providers.CustomApiSample
{
    public sealed partial class CustomApiSampleProvider
    {
        /// <inheritdoc/>
        public async Task<AIBatchSubmission> SubmitBatchAsync(IReadOnlyList<(string CustomId, AIRequestCall Request)> items, CancellationToken cancellationToken = default)
        {
            if (items == null || items.Count == 0)
            {
                throw new ArgumentException("At least one batch item is required.", nameof(items));
            }

            var requests = new JArray();
            var customIds = new List<string>();
            foreach (var (customId, request) in items)
            {
                var (_, body) = await this.EncodeBatchItemAsync(request, cancellationToken).ConfigureAwait(false);
                requests.Add(new JObject
                {
                    ["custom_id"] = customId,
                    ["body"] = body,
                });
                customIds.Add(customId);
            }

            using var client = this.CreateBatchHttpClient();
            this.ApplyBatchAuthentication(client);
            using var content = new StringContent(new JObject
            {
                ["requests"] = requests,
                ["completionWindow"] = "24h",
            }.ToString(Formatting.None), Encoding.UTF8, "application/json");
            using var response = await client.PostAsync(this.BuildFullUrl("/v1/batches"), content, cancellationToken).ConfigureAwait(false);
            var responseText = await response.Content.ReadAsStringAsync(cancellationToken).ConfigureAwait(false);
            if (!response.IsSuccessStatusCode)
            {
                throw new InvalidOperationException($"Batch submission failed with HTTP {(int)response.StatusCode}: {responseText}");
            }

            var batchId = JObject.Parse(responseText)["batchId"]?.ToString() ?? JObject.Parse(responseText)["id"]?.ToString();
            if (string.IsNullOrWhiteSpace(batchId))
            {
                throw new InvalidOperationException("Batch submission response did not contain a batch id.");
            }

            return new AIBatchSubmission(batchId, this.Name, customIds.AsReadOnly());
        }

        /// <inheritdoc/>
        public async Task<AIBatchStatus> GetBatchStatusAsync(AIBatchSubmission submission, CancellationToken cancellationToken = default)
        {
            if (submission == null)
            {
                throw new ArgumentNullException(nameof(submission));
            }

            var json = await this.GetBatchJsonAsync(submission.BatchId, cancellationToken).ConfigureAwait(false);
            var status = json["status"]?.ToString()?.ToLowerInvariant();
            switch (status)
            {
                case "queued":
                case "submitted":
                    return new AIBatchStatus(submission.BatchId, AIBatchState.Submitted);
                case "running":
                case "in_progress":
                    return new AIBatchStatus(submission.BatchId, AIBatchState.InProgress, completedCount: json["completedCount"]?.Value<int?>());
                case "succeeded":
                case "completed":
                    var payload = ExtractResultsPayload(json);
                    return string.IsNullOrWhiteSpace(payload)
                        ? new AIBatchStatus(submission.BatchId, AIBatchState.Failed, "Batch completed without inline results.")
                        : this.ParseBatchResultsFiles(new[] { payload }, submission.BatchId);
                case "failed":
                    return new AIBatchStatus(submission.BatchId, AIBatchState.Failed, json["error"]?["message"]?.ToString() ?? json["error"]?.ToString());
                case "cancelled":
                    return new AIBatchStatus(submission.BatchId, AIBatchState.Cancelled);
                case "expired":
                    return new AIBatchStatus(submission.BatchId, AIBatchState.Expired);
                default:
                    return new AIBatchStatus(submission.BatchId, AIBatchState.Submitted);
            }
        }

        /// <inheritdoc/>
        public async Task CancelBatchAsync(AIBatchSubmission submission, CancellationToken cancellationToken = default)
        {
            if (submission == null)
            {
                throw new ArgumentNullException(nameof(submission));
            }

            using var client = this.CreateBatchHttpClient();
            this.ApplyBatchAuthentication(client);
            using var response = await client.PostAsync(this.BuildFullUrl($"/v1/batches/{submission.BatchId}:cancel"), null, cancellationToken).ConfigureAwait(false);
            if (!response.IsSuccessStatusCode)
            {
                var responseText = await response.Content.ReadAsStringAsync(cancellationToken).ConfigureAwait(false);
                throw new InvalidOperationException($"Batch cancellation failed with HTTP {(int)response.StatusCode}: {responseText}");
            }
        }

        /// <inheritdoc/>
        public async Task<IReadOnlyList<string>> DownloadBatchResultsAsync(AIBatchSubmission submission, CancellationToken cancellationToken = default)
        {
            if (submission == null)
            {
                throw new ArgumentNullException(nameof(submission));
            }

            var json = await this.GetBatchJsonAsync(submission.BatchId, cancellationToken).ConfigureAwait(false);
            var payload = ExtractResultsPayload(json);
            return string.IsNullOrWhiteSpace(payload) ? Array.Empty<string>() : new[] { payload };
        }

        /// <inheritdoc/>
        public AIBatchStatus ParseBatchResultsFiles(IReadOnlyList<string> fileContents, string? batchId = null)
        {
            var results = new Dictionary<string, JObject>(StringComparer.Ordinal);
            var messages = new List<SHRuntimeMessage>();

            foreach (var content in fileContents ?? Array.Empty<string>())
            {
                JToken token;
                try
                {
                    token = JToken.Parse(content);
                }
                catch (JsonException ex)
                {
                    messages.Add(new SHRuntimeMessage(SHRuntimeMessageSeverity.Error, SHRuntimeMessageOrigin.Provider, SHMessageCode.BatchItemError, $"Batch result payload is not valid JSON: {ex.Message}"));
                    continue;
                }

                JArray? resultArray;
                if (token is JArray array)
                {
                    resultArray = array;
                }
                else if (token is JObject batchObject && batchObject["results"] is JArray nestedResults)
                {
                    resultArray = nestedResults;
                }
                else
                {
                    resultArray = null;
                }

                if (resultArray == null)
                {
                    messages.Add(new SHRuntimeMessage(SHRuntimeMessageSeverity.Error, SHRuntimeMessageOrigin.Provider, SHMessageCode.BatchItemError, "Custom batch result payload does not contain a results array."));
                    continue;
                }

                foreach (var item in resultArray.OfType<JObject>())
                {
                    var customId = item["custom_id"]?.ToString() ?? item["customId"]?.ToString();
                    if (string.IsNullOrWhiteSpace(customId) || results.ContainsKey(customId))
                    {
                        continue;
                    }

                    var errorText = item["error"]?["message"]?.ToString() ?? item["error"]?.ToString();
                    if (!string.IsNullOrWhiteSpace(errorText))
                    {
                        messages.Add(new SHRuntimeMessage(SHRuntimeMessageSeverity.Error, SHRuntimeMessageOrigin.Provider, SHMessageCode.BatchItemError, $"Batch item {customId}: {errorText}"));
                        continue;
                    }

                    if (item["output"] is JObject output)
                    {
                        results[customId] = output;
                    }
                }
            }

            return new AIBatchStatus(batchId ?? string.Empty, results, messages);
        }

        private void ApplyBatchAuthentication(HttpClient client)
        {
            var apiKey = this.GetApiKey();
            if (string.IsNullOrWhiteSpace(apiKey))
            {
                throw new InvalidOperationException($"{this.Name} API key is not configured or is invalid.");
            }

            client.DefaultRequestHeaders.Remove("x-api-key");
            client.DefaultRequestHeaders.TryAddWithoutValidation("x-api-key", apiKey);
        }

        private async Task<JObject> GetBatchJsonAsync(string batchId, CancellationToken cancellationToken)
        {
            using var client = this.CreateBatchHttpClient();
            this.ApplyBatchAuthentication(client);
            using var response = await client.GetAsync(this.BuildFullUrl($"/v1/batches/{batchId}"), cancellationToken).ConfigureAwait(false);
            var responseText = await response.Content.ReadAsStringAsync(cancellationToken).ConfigureAwait(false);
            if (!response.IsSuccessStatusCode)
            {
                throw new InvalidOperationException($"Batch status failed with HTTP {(int)response.StatusCode}: {responseText}");
            }

            return JObject.Parse(responseText);
        }

        private static string? ExtractResultsPayload(JObject? batchJson)
        {
            if (batchJson?["results"] != null)
            {
                return batchJson.ToString(Formatting.None);
            }

            return batchJson?["output"]?.ToString();
        }
    }
}
