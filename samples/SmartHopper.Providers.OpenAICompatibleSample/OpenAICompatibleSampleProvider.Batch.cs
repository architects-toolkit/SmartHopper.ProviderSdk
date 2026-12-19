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
using System.Net.Http.Headers;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using SmartHopper.ProviderSdk.AICall.Batch;
using SmartHopper.ProviderSdk.AICall.Core.Requests;

namespace SmartHopper.Providers.OpenAICompatibleSample
{
    public sealed partial class OpenAICompatibleSampleProvider
    {
        /// <inheritdoc/>
        public async Task<AIBatchSubmission> SubmitBatchAsync(
            IReadOnlyList<(string CustomId, AIRequestCall Request)> items,
            CancellationToken cancellationToken = default)
        {
            if (items == null || items.Count == 0)
            {
                throw new ArgumentException("At least one batch item is required.", nameof(items));
            }

            string? batchEndpoint = null;
            string? batchModel = null;
            var requests = new JArray();
            var customIds = new List<string>();

            foreach (var (customId, request) in items)
            {
                var (prepared, body) = await this.EncodeBatchItemAsync(request, cancellationToken).ConfigureAwait(false);
                ValidateBatchTextOnly(body);

                var endpoint = ToBatchEndpoint(prepared.Endpoint);
                if (batchEndpoint == null)
                {
                    batchEndpoint = endpoint;
                }
                else if (!string.Equals(batchEndpoint, endpoint, StringComparison.OrdinalIgnoreCase))
                {
                    throw new InvalidOperationException($"All batch items must use the same endpoint. Expected '{batchEndpoint}', found '{endpoint}'.");
                }

                if (batchModel == null)
                {
                    batchModel = prepared.Model;
                }
                else if (!string.Equals(batchModel, prepared.Model, StringComparison.OrdinalIgnoreCase))
                {
                    throw new InvalidOperationException($"All batch items must use the same model. Expected '{batchModel}', found '{prepared.Model}'.");
                }

                requests.Add(new JObject
                {
                    ["custom_id"] = customId,
                    ["body"] = body,
                });
                customIds.Add(customId);
            }

            var payload = new JObject
            {
                ["endpoint"] = batchEndpoint,
                ["model"] = batchModel,
                ["completion_window"] = "24h",
                ["requests"] = requests,
            };

            using var client = this.CreateBatchHttpClient();
            this.ApplyBatchHeaders(client);
            using var content = new StringContent(payload.ToString(Formatting.None), Encoding.UTF8, "application/json");
            using var response = await client.PostAsync(this.BuildBatchUrl("api/beta/batches"), content, cancellationToken).ConfigureAwait(false);
            var responseText = await response.Content.ReadAsStringAsync(cancellationToken).ConfigureAwait(false);
            if (!response.IsSuccessStatusCode && (int)response.StatusCode != 202)
            {
                throw new InvalidOperationException($"Batch submission failed with HTTP {(int)response.StatusCode}: {responseText}");
            }

            var batchId = JObject.Parse(responseText)["id"]?.ToString();
            if (string.IsNullOrWhiteSpace(batchId))
            {
                throw new InvalidOperationException("Batch submission response did not contain an id.");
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
            var status = json["status"]?.ToString();
            switch (status?.ToLowerInvariant())
            {
                case "validating":
                case "in_progress":
                case "finalizing":
                    var requestCounts = json["request_counts"] as JObject;
                    return new AIBatchStatus(submission.BatchId, AIBatchState.InProgress, completedCount: requestCounts?["completed"]?.Value<int?>());
                case "completed":
                    var results = json["results"];
                    if (results == null || !results.HasValues)
                    {
                        return new AIBatchStatus(submission.BatchId, AIBatchState.Failed, "Batch completed without results.");
                    }

                    var parsed = this.ParseBatchResultsFiles(new[] { results.ToString(Formatting.None) }, submission.BatchId);
                    if ((parsed.Results?.Count ?? 0) == 0 && (parsed.Messages?.Count ?? 0) == 0)
                    {
                        return new AIBatchStatus(submission.BatchId, AIBatchState.Failed, "No results found in completed batch.");
                    }

                    return parsed;
                case "failed":
                    return new AIBatchStatus(submission.BatchId, AIBatchState.Failed, json["error"]?.ToString());
                case "cancelled":
                case "cancelling":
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
            this.ApplyBatchHeaders(client);
            using var response = await client.PostAsync(this.BuildBatchUrl($"api/beta/batches/{submission.BatchId}/cancel"), null, cancellationToken).ConfigureAwait(false);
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
            var results = json["results"];
            return results == null || !results.HasValues
                ? Array.Empty<string>()
                : new[] { results.ToString(Formatting.None) };
        }

        /// <inheritdoc/>
        public AIBatchStatus ParseBatchResultsFiles(IReadOnlyList<string> fileContents, string? batchId = null)
        {
            if (fileContents == null || fileContents.Count == 0)
            {
                return new AIBatchStatus(batchId ?? string.Empty, AIBatchState.Failed, "No batch result contents provided.");
            }

            return AIBatchResultParser.ParseResultContents(fileContents, batchId ?? string.Empty);
        }

        private void ApplyBatchHeaders(HttpClient client)
        {
            var apiKey = this.GetApiKey();
            if (string.IsNullOrWhiteSpace(apiKey))
            {
                throw new InvalidOperationException($"{this.Name} API key is not configured or is invalid.");
            }

            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", apiKey);
            client.DefaultRequestHeaders.Remove("X-Title");
            client.DefaultRequestHeaders.TryAddWithoutValidation("X-Title", "SmartHopper OpenAI-compatible sample");
        }

        private Uri BuildBatchUrl(string relativePath)
        {
            var authority = this.DefaultServerUrl.GetLeftPart(UriPartial.Authority);
            return new Uri(new Uri(authority + "/", UriKind.Absolute), relativePath);
        }

        private async Task<JObject> GetBatchJsonAsync(string batchId, CancellationToken cancellationToken)
        {
            using var client = this.CreateBatchHttpClient();
            this.ApplyBatchHeaders(client);
            using var response = await client.GetAsync(this.BuildBatchUrl($"api/beta/batches/{batchId}"), cancellationToken).ConfigureAwait(false);
            var responseText = await response.Content.ReadAsStringAsync(cancellationToken).ConfigureAwait(false);
            if (!response.IsSuccessStatusCode)
            {
                throw new InvalidOperationException($"Batch status failed with HTTP {(int)response.StatusCode}: {responseText}");
            }

            return JObject.Parse(responseText);
        }

        private static string ToBatchEndpoint(string endpoint)
        {
            if (string.IsNullOrWhiteSpace(endpoint))
            {
                return "/v1/chat/completions";
            }

            if (endpoint.StartsWith("/v1/", StringComparison.OrdinalIgnoreCase))
            {
                return endpoint;
            }

            var normalized = endpoint.TrimStart('/');
            return string.Equals(normalized, "chat/completions", StringComparison.OrdinalIgnoreCase)
                ? "/v1/chat/completions"
                : "/v1/" + normalized;
        }

        private static void ValidateBatchTextOnly(JObject body)
        {
            var messages = body?["messages"] as JArray;
            if (messages == null)
            {
                return;
            }

            foreach (var part in messages.OfType<JObject>()
                .Select(message => message["content"])
                .OfType<JArray>()
                .SelectMany(parts => parts.OfType<JObject>()))
            {
                var type = part["type"]?.ToString() ?? string.Empty;
                if (string.Equals(type, "image_url", StringComparison.OrdinalIgnoreCase)
                    || string.Equals(type, "audio_url", StringComparison.OrdinalIgnoreCase)
                    || string.Equals(type, "video_url", StringComparison.OrdinalIgnoreCase)
                    || string.Equals(type, "file", StringComparison.OrdinalIgnoreCase)
                    || part["image_url"] != null
                    || part["audio_url"] != null
                    || part["video_url"] != null
                    || part["file"] != null)
                {
                    throw new InvalidOperationException("Batch requests are text-only in this sample. Use the synchronous API for multimodal requests.");
                }
            }
        }
    }
}
