/*
 * SmartHopper Provider SDK
 * Copyright (c) 2024-2026 Marc Roca Musach + SmartHopper Community
 *
 * Licensed under the MIT License. See LICENSE in the repository root
 * for license information.
 */

using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Newtonsoft.Json.Linq;
using SmartHopper.ProviderSdk.AICall.Batch;
using SmartHopper.ProviderSdk.AICall.Core;
using SmartHopper.ProviderSdk.AICall.Core.Base;
using SmartHopper.ProviderSdk.AICall.Core.Interactions;
using SmartHopper.ProviderSdk.AICall.Core.Requests;
using SmartHopper.ProviderSdk.AICall.Metrics;
using SmartHopper.ProviderSdk.AIModels;
using SmartHopper.ProviderSdk.AIProviders;
using SmartHopper.ProviderSdk.Diagnostics;

namespace SmartHopper.Providers.CustomApiSample
{
    /// <summary>
    /// Complete reference implementation for a provider whose JSON wire format is deliberately
    /// not OpenAI-compatible. The sample uses a compact custom contract:
    /// POST /v1/generate with input parts, instructions, generationConfig, and candidates in the response.
    /// </summary>
    public sealed partial class CustomApiSampleProvider : AIProvider<CustomApiSampleProvider>, IAIBatchProvider
    {
        /// <summary>Default API root used until the user configures another compatible service.</summary>
        public const string DefaultBaseUrl = "https://api.example.com";

        private CustomApiSampleProvider()
        {
            this.Models = new CustomApiSampleProviderModels(this);
        }

        /// <inheritdoc/>
        public override string Name => "CustomApiSample";

        /// <inheritdoc/>
        public override Uri DefaultServerUrl
        {
            get
            {
                var configured = this.GetSetting<string>("BaseUrl");
                return Uri.TryCreate(configured, UriKind.Absolute, out var uri)
                    ? uri
                    : new Uri(DefaultBaseUrl);
            }
        }

        /// <inheritdoc/>
        public override bool IsEnabled => true;

        /// <inheritdoc/>
        public override bool IsConfigured => this.IsSettingConfigured("ApiKey");

        /// <inheritdoc/>
        public override Image Icon => this.LoadIconFromResources(Array.Empty<byte>());

        /// <inheritdoc/>
        protected override async Task<AIRequestCall> PreCallCoreAsync(AIRequestCall outbound, CancellationToken cancellationToken = default)
        {
            if (outbound == null)
            {
                throw new ArgumentNullException(nameof(outbound));
            }

            await base.PreCallCoreAsync(outbound, cancellationToken).ConfigureAwait(false);

            outbound.HttpMethod = "POST";
            outbound.ContentType = "application/json";
            outbound.Authentication = "x-api-key";
            outbound.Headers["X-Custom-Api-Version"] = "2026-01-01";

            if (string.Equals(outbound.Endpoint, "/models", StringComparison.OrdinalIgnoreCase))
            {
                outbound.HttpMethod = "GET";
                outbound.RequestKind = AIRequestKind.Backoffice;
            }
            else
            {
                outbound.Endpoint = outbound.WantsStreaming ? "/v1/generate:stream" : "/v1/generate";
            }

            return outbound;
        }

        /// <inheritdoc/>
        public override string Encode(AIRequestCall request)
        {
            if (request == null)
            {
                throw new ArgumentNullException(nameof(request));
            }

            if (request.HttpMethod == "GET" || request.HttpMethod == "DELETE")
            {
                return string.Empty;
            }

            if (!request.Endpoint.Contains("/v1/generate", StringComparison.OrdinalIgnoreCase))
            {
                throw new NotSupportedException($"Unsupported custom sample endpoint: {request.Endpoint}");
            }

            var parameters = request.Parameters ?? AIRequestParameters.Empty;
            var interactions = this.MergeSystemAndSummary(request.Body.Interactions);
            var body = new JObject
            {
                ["model"] = request.Model,
                ["instructions"] = ExtractInstructions(interactions),
                ["input"] = BuildInputMessages(interactions),
                ["generationConfig"] = new JObject
                {
                    ["temperature"] = parameters.Temperature ?? this.GetSetting<double>("Temperature"),
                    ["maxOutputTokens"] = parameters.MaxTokens ?? this.GetSetting<int>("MaxTokens"),
                },
            };

            if (parameters.TopP.HasValue)
            {
                (body["generationConfig"] as JObject)!["topP"] = parameters.TopP.Value;
            }

            if (parameters.Seed.HasValue)
            {
                (body["generationConfig"] as JObject)!["seed"] = parameters.Seed.Value;
            }

            if (!string.IsNullOrWhiteSpace(request.Body.JsonOutputSchema))
            {
                body["responseSchema"] = JObject.Parse(request.Body.JsonOutputSchema);
            }

            if (!string.IsNullOrWhiteSpace(request.Body.ToolFilter))
            {
                var openAiTools = this.GetFormattedTools(request.Body.ToolFilter, request.ToolSurface);
                if (openAiTools != null && openAiTools.Count > 0)
                {
                    body["tools"] = new JArray(openAiTools.OfType<JObject>().Select(tool => new JObject
                    {
                        ["name"] = tool["function"]?["name"]?.ToString(),
                        ["description"] = tool["function"]?["description"]?.ToString(),
                        ["parameters"] = tool["function"]?["parameters"],
                    }));
                    body["toolMode"] = request.ForceToolCall ? "required" : "auto";
                }
            }

            return body.ToString(Newtonsoft.Json.Formatting.None);
        }

        /// <inheritdoc/>
        public override string Encode(IAIInteraction interaction)
        {
            return EncodeInteraction(interaction)?.ToString(Newtonsoft.Json.Formatting.None) ?? string.Empty;
        }

        /// <inheritdoc/>
        public override List<IAIInteraction> Decode(JObject response)
        {
            var interactions = new List<IAIInteraction>();
            if (response == null)
            {
                return interactions;
            }

            if (response["error"] is JObject error)
            {
                interactions.Add(new AIInteractionRuntimeMessage
                {
                    Severity = SHRuntimeMessageSeverity.Error,
                    Content = error["message"]?.ToString() ?? error.ToString(Newtonsoft.Json.Formatting.None),
                });
                return interactions;
            }

            var candidate = (response["candidates"] as JArray)?.FirstOrDefault() as JObject;
            var parts = ((candidate?["output"] as JObject)?["parts"] as JArray) ?? new JArray();
            var metrics = DecodeMetrics(response, candidate, this.Name);

            var text = string.Concat(parts.OfType<JObject>()
                .Where(part => string.Equals(part["type"]?.ToString(), "text", StringComparison.OrdinalIgnoreCase))
                .Select(part => part["text"]?.ToString()));
            var reasoning = string.Concat(parts.OfType<JObject>()
                .Where(part => string.Equals(part["type"]?.ToString(), "reasoning", StringComparison.OrdinalIgnoreCase))
                .Select(part => part["text"]?.ToString()));

            if (!string.IsNullOrWhiteSpace(text) || !string.IsNullOrWhiteSpace(reasoning))
            {
                interactions.Add(new AIInteractionText
                {
                    Agent = AIAgent.Assistant,
                    Content = text,
                    Reasoning = reasoning,
                    Metrics = metrics,
                });
            }

            foreach (var toolPart in parts.OfType<JObject>().Where(part => string.Equals(part["type"]?.ToString(), "tool_call", StringComparison.OrdinalIgnoreCase)))
            {
                interactions.Add(new AIInteractionToolCall
                {
                    Id = toolPart["id"]?.ToString() ?? string.Empty,
                    Name = toolPart["name"]?.ToString() ?? string.Empty,
                    Arguments = toolPart["arguments"] as JObject ?? new JObject(),
                    Metrics = metrics,
                });
            }

            return interactions;
        }

        private static AIMetrics DecodeMetrics(JObject response, JObject? candidate, string providerName)
        {
            var usage = response["usage"] as JObject;
            var quantities = new Dictionary<string, double>(StringComparer.Ordinal);
            var inputTokens = usage?["inputTokens"]?.Value<double>() ?? 0d;
            var outputTokens = usage?["outputTokens"]?.Value<double>() ?? 0d;
            if (inputTokens != 0d)
            {
                quantities[AIQuantityKey.Key(AIQuantityKey.TextInput, AIPriceUnit.Token)] = inputTokens;
            }

            if (outputTokens != 0d)
            {
                quantities[AIQuantityKey.Key(AIQuantityKey.TextOutput, AIPriceUnit.Token)] = outputTokens;
            }

            return new AIMetrics
            {
                Provider = providerName,
                Model = response["model"]?.ToString() ?? string.Empty,
                Quantities = quantities,
                FinishReason = candidate?["finishReason"]?.ToString() ?? "stop",
            };
        }
    }
}
