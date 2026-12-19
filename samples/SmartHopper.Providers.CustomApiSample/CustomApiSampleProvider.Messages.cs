/*
 * SmartHopper Provider SDK
 * Copyright (c) 2024-2026 Marc Roca Musach + SmartHopper Community
 *
 * Licensed under the MIT License. See LICENSE in the repository root
 * for license information.
 */

using System.Collections.Generic;
using System.Linq;
using Newtonsoft.Json.Linq;
using SmartHopper.ProviderSdk.AICall.Core.Base;
using SmartHopper.ProviderSdk.AICall.Core.Interactions;

namespace SmartHopper.Providers.CustomApiSample
{
    public sealed partial class CustomApiSampleProvider
    {
        private static string ExtractInstructions(IReadOnlyList<IAIInteraction> interactions)
        {
            return string.Join("\n\n", interactions
                .OfType<AIInteractionText>()
                .Where(text => text.Agent == AIAgent.System)
                .Select(text => text.Content)
                .Where(content => !string.IsNullOrWhiteSpace(content)));
        }

        private static JArray BuildInputMessages(IReadOnlyList<IAIInteraction> interactions)
        {
            var input = new JArray();
            foreach (var interaction in interactions.Where(i => i.Agent != AIAgent.System))
            {
                var encoded = EncodeInteraction(interaction);
                if (encoded != null)
                {
                    input.Add(encoded);
                }
            }

            return input;
        }

        private static JObject? EncodeInteraction(IAIInteraction interaction)
        {
            if (interaction == null || interaction is AIInteractionRuntimeMessage)
            {
                return null;
            }

            var role = interaction.Agent switch
            {
                AIAgent.Context => "user",
                AIAgent.User => "user",
                AIAgent.Assistant => "assistant",
                AIAgent.ToolCall => "assistant",
                AIAgent.ToolResult => "tool",
                _ => null,
            };
            if (role == null)
            {
                return null;
            }

            var parts = new JArray();
            if (interaction is AIInteractionText text)
            {
                parts.Add(new JObject
                {
                    ["type"] = "text",
                    ["text"] = text.Content ?? string.Empty,
                });
                if (!string.IsNullOrWhiteSpace(text.Reasoning))
                {
                    parts.Add(new JObject
                    {
                        ["type"] = "reasoning",
                        ["text"] = text.Reasoning,
                    });
                }
            }
            else if (interaction is AIInteractionToolResult toolResult)
            {
                parts.Add(new JObject
                {
                    ["type"] = "tool_result",
                    ["id"] = toolResult.Id,
                    ["name"] = toolResult.Name,
                    ["result"] = toolResult.Result ?? new JObject(),
                });
            }
            else if (interaction is AIInteractionToolCall toolCall)
            {
                parts.Add(new JObject
                {
                    ["type"] = "tool_call",
                    ["id"] = toolCall.Id,
                    ["name"] = toolCall.Name,
                    ["arguments"] = toolCall.Arguments ?? new JObject(),
                });
            }
            else if (interaction is AIInteractionImage image)
            {
                if (!string.IsNullOrWhiteSpace(image.OriginalPrompt))
                {
                    parts.Add(new JObject
                    {
                        ["type"] = "text",
                        ["text"] = image.OriginalPrompt,
                    });
                }

                var imagePart = new JObject
                {
                    ["type"] = "image",
                    ["mimeType"] = image.MimeType ?? "image/png",
                };
                if (image.ImageUrl != null)
                {
                    imagePart["url"] = image.ImageUrl.ToString();
                }
                else if (!string.IsNullOrWhiteSpace(image.ImageData))
                {
                    imagePart["data"] = image.ImageData;
                }

                parts.Add(imagePart);
            }
            else
            {
                parts.Add(new JObject
                {
                    ["type"] = "text",
                    ["text"] = string.Empty,
                });
            }

            return new JObject
            {
                ["role"] = role,
                ["parts"] = parts,
            };
        }
    }
}
