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
namespace SmartHopper.ProviderSdk.AICall.Core.Interactions
{
    /// <summary>
    /// Convenience extensions for safely accessing <see cref="AIInteractionToolCall"/> data.
    /// </summary>
    public static class AIInteractionToolCallExtensions
    {
        /// <summary>
        /// Returns the tool call arguments, or an empty <see cref="JObject"/> when the tool call
        /// or its arguments are <c>null</c>.
        /// </summary>
        /// <param name="toolCall">The tool call to read arguments from.</param>
        /// <returns>The tool call arguments, or an empty <see cref="JObject"/>.</returns>
        public static JObject GetArgumentsOrEmpty(this AIInteractionToolCall toolCall)
        {
            return toolCall?.Arguments ?? new JObject();
        }

        /// <summary>
        /// Returns the images attached to a tool result that are marked for model consumption
        /// (<see cref="ToolResultImage.SendToModel"/>). Provider codecs use this to emit image
        /// content natively; display-only images are never returned.
        /// </summary>
        /// <param name="toolResult">The tool result to read images from.</param>
        /// <returns>Model-bound images, or an empty list.</returns>
        public static List<ToolResultImage> GetModelImages(this AIInteractionToolResult toolResult)
        {
            if (toolResult?.Images == null)
            {
                return new List<ToolResultImage>();
            }

            return toolResult.Images
                .Where(i => i != null && i.IsModelVisible)
                .ToList();
        }
    }
}
