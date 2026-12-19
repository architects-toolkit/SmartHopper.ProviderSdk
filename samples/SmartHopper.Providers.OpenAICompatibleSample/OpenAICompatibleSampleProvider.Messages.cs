/*
 * SmartHopper Provider SDK
 * Copyright (c) 2024-2026 Marc Roca Musach + SmartHopper Community
 *
 * Licensed under the MIT License. See LICENSE in the repository root
 * for license information.
 */

using System.Collections.Generic;
using Newtonsoft.Json.Linq;
using SmartHopper.ProviderSdk.AICall.Core.Interactions;

namespace SmartHopper.Providers.OpenAICompatibleSample
{
    public sealed partial class OpenAICompatibleSampleProvider
    {
        private JArray BuildChatMessages(IReadOnlyList<IAIInteraction> interactions)
        {
            var messages = new JArray();
            foreach (var interaction in this.MergeSystemAndSummary(interactions))
            {
                var encoded = EncodeInteraction(interaction);
                if (encoded is JArray array)
                {
                    foreach (var item in array)
                    {
                        messages.Add(item);
                    }
                }
                else if (encoded != null)
                {
                    messages.Add(encoded);
                }
            }

            return messages;
        }

        private static JToken? EncodeInteraction(IAIInteraction interaction)
        {
            if (interaction == null || interaction is AIInteractionRuntimeMessage)
            {
                return null;
            }

            var role = OpenAICompatibleRoleMapper.MapRole(interaction.Agent);
            if (role == null)
            {
                return null;
            }

            var message = new JObject { ["role"] = role };

            if (interaction is AIInteractionText text)
            {
                message["content"] = text.Content ?? string.Empty;
                if (!string.IsNullOrWhiteSpace(text.Reasoning))
                {
                    message["reasoning_content"] = text.Reasoning;
                }

                return message;
            }

            if (interaction is AIInteractionToolResult toolResult)
            {
                message["tool_call_id"] = toolResult.Id;
                message["content"] = toolResult.Result?.ToString(Newtonsoft.Json.Formatting.None) ?? string.Empty;
                return message;
            }

            if (interaction is AIInteractionToolCall toolCall)
            {
                message["content"] = string.Empty;
                message["tool_calls"] = new JArray
                {
                    new JObject
                    {
                        ["id"] = toolCall.Id ?? string.Empty,
                        ["type"] = "function",
                        ["function"] = new JObject
                        {
                            ["name"] = toolCall.Name ?? string.Empty,
                            ["arguments"] = toolCall.Arguments?.ToString(Newtonsoft.Json.Formatting.None) ?? "{}",
                        },
                    },
                };
                return message;
            }

            if (interaction is AIInteractionImage image)
            {
                var parts = new JArray();
                if (!string.IsNullOrWhiteSpace(image.OriginalPrompt))
                {
                    parts.Add(new JObject
                    {
                        ["type"] = "text",
                        ["text"] = image.OriginalPrompt,
                    });
                }

                var imageUrl = image.ImageUrl?.ToString();
                if (string.IsNullOrWhiteSpace(imageUrl) && !string.IsNullOrWhiteSpace(image.ImageData))
                {
                    imageUrl = $"data:{image.MimeType ?? "image/png"};base64,{image.ImageData}";
                }

                if (!string.IsNullOrWhiteSpace(imageUrl))
                {
                    parts.Add(new JObject
                    {
                        ["type"] = "image_url",
                        ["image_url"] = new JObject { ["url"] = imageUrl },
                    });
                }

                message["content"] = parts.Count > 0 ? parts : string.Empty;
                return message;
            }

            message["content"] = string.Empty;
            return message;
        }
    }
}
