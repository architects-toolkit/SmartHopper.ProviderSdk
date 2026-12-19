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
using SmartHopper.ProviderSdk.AICall.JsonSchemas;
using SmartHopper.ProviderSdk.AICall.Metrics;
using SmartHopper.ProviderSdk.AIProviders;
using SmartHopper.ProviderSdk.Diagnostics;
using SmartHopper.ProviderSdk.Streaming;

namespace SmartHopper.Providers.OpenAICompatibleSample
{
    /// <summary>
    /// Complete reference implementation for a text/vision/tool-capable provider using the
    /// OpenAI Chat Completions wire shape. It intentionally stays small, but every lifecycle
    /// piece is present: settings, models, encoding, decoding, streaming, and batch plumbing.
    /// </summary>
    public sealed partial class OpenAICompatibleSampleProvider : OpenAICompatibleProvider<OpenAICompatibleSampleProvider>, IAIBatchProvider
    {
        /// <summary>Default API root used until the user configures another compatible service.</summary>
        public const string DefaultBaseUrl = "https://openrouter.ai/api/v1";

        private OpenAICompatibleSampleProvider()
        {
            this.Models = new OpenAICompatibleSampleProviderModels(this);
            JsonSchemaAdapterRegistry.Register(new OpenAICompatibleJsonSchemaAdapter(this.Name));
        }

        /// <inheritdoc/>
        public override string Name => "OpenAICompatibleSample";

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
            outbound.Authentication = "bearer";
            outbound.Headers["X-Title"] = "SmartHopper OpenAI-compatible sample";

            if (string.Equals(outbound.Endpoint, "/models", StringComparison.OrdinalIgnoreCase))
            {
                outbound.HttpMethod = "GET";
                outbound.RequestKind = AIRequestKind.Backoffice;
            }
            else
            {
                outbound.Endpoint = "/chat/completions";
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

            if (!request.Endpoint.Contains("/chat/completions", StringComparison.OrdinalIgnoreCase))
            {
                throw new NotSupportedException($"Unsupported OpenAI-compatible sample endpoint: {request.Endpoint}");
            }

            var parameters = request.Parameters ?? AIRequestParameters.Empty;
            var messages = this.BuildChatMessages(request.Body.Interactions);
            var body = new JObject
            {
                ["model"] = request.Model,
                ["messages"] = messages,
            };

            var temperature = parameters.Temperature ?? this.GetSetting<double>("Temperature");
            if (temperature >= 0)
            {
                body["temperature"] = temperature;
            }

            var maxTokens = parameters.MaxTokens ?? this.GetSetting<int>("MaxTokens");
            if (maxTokens > 0)
            {
                body["max_tokens"] = maxTokens;
            }

            if (parameters.TopP.HasValue)
            {
                body["top_p"] = parameters.TopP.Value;
            }

            if (parameters.Seed.HasValue)
            {
                body["seed"] = parameters.Seed.Value;
            }

            if (!string.IsNullOrWhiteSpace(request.Body.JsonOutputSchema)
                && this.TryWrapJsonSchema(request.Body.JsonOutputSchema, out var wrappedSchema, out _))
            {
                body["response_format"] = new JObject
                {
                    ["type"] = "json_schema",
                    ["json_schema"] = new JObject
                    {
                        ["name"] = "smarthopper_response",
                        ["strict"] = true,
                        ["schema"] = wrappedSchema,
                    },
                };
            }

            if (!string.IsNullOrWhiteSpace(request.Body.ToolFilter))
            {
                var tools = this.GetFormattedTools(request.Body.ToolFilter, request.ToolSurface);
                this.ApplyOpenAICompatibleToolChoice(body, request, tools, this.Name);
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

            var choice = (response["choices"] as JArray)?.FirstOrDefault() as JObject;
            var message = (choice?["message"] ?? choice?["delta"]) as JObject;
            if (message == null)
            {
                return interactions;
            }

            var metrics = this.DecodeOpenAICompatibleMetrics(response);
            var content = ExtractTextContent(message["content"]);
            var reasoning = message["reasoning_content"]?.ToString() ?? message["reasoning"]?.ToString();
            if (!string.IsNullOrWhiteSpace(content) || !string.IsNullOrWhiteSpace(reasoning))
            {
                interactions.Add(new AIInteractionText
                {
                    Agent = AIAgent.Assistant,
                    Content = content ?? string.Empty,
                    Reasoning = reasoning ?? string.Empty,
                    Metrics = metrics,
                });
            }

            if (message["tool_calls"] is JArray toolCalls)
            {
                foreach (var toolCall in toolCalls.OfType<JObject>())
                {
                    var function = toolCall["function"] as JObject;
                    interactions.Add(new AIInteractionToolCall
                    {
                        Id = toolCall["id"]?.ToString() ?? string.Empty,
                        Name = function?["name"]?.ToString() ?? string.Empty,
                        Arguments = ParseArguments(function?["arguments"]),
                        Metrics = metrics,
                    });
                }
            }

            return interactions;
        }

        private static string ExtractTextContent(JToken? contentToken)
        {
            if (contentToken == null || contentToken.Type == JTokenType.Null)
            {
                return string.Empty;
            }

            if (contentToken.Type == JTokenType.String)
            {
                return contentToken.ToString();
            }

            if (contentToken is not JArray parts)
            {
                return contentToken.ToString();
            }

            return string.Concat(parts.OfType<JObject>()
                .Where(part => string.Equals(part["type"]?.ToString(), "text", StringComparison.OrdinalIgnoreCase)
                    || string.Equals(part["type"]?.ToString(), "output_text", StringComparison.OrdinalIgnoreCase))
                .Select(part => part["text"]?.ToString()));
        }

        private static JObject ParseArguments(JToken? argumentsToken)
        {
            if (argumentsToken == null)
            {
                return new JObject();
            }

            if (argumentsToken is JObject argumentsObject)
            {
                return argumentsObject;
            }

            try
            {
                return JObject.Parse(argumentsToken.ToString());
            }
            catch (Newtonsoft.Json.JsonException)
            {
                return new JObject();
            }
        }
    }
}
