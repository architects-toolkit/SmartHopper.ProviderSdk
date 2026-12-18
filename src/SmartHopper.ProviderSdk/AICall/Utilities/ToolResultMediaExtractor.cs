/*
 * SmartHopper Provider SDK
 * Copyright (c) 2024-2026 Marc Roca Musach + SmartHopper Community
 *
 * Licensed under the MIT License. See LICENSE in the repository root
 * for license information.
 */

using System;
using System.Collections.Generic;
using Newtonsoft.Json.Linq;
using SmartHopper.ProviderSdk.AICall.Core.Interactions;

namespace SmartHopper.ProviderSdk.AICall.Utilities
{
    /// <summary>
    /// Extracts image payloads from tool-result JSON into <see cref="ToolResultImage"/> objects.
    /// Convention: a tool result may carry "imageBase64" + "mimeType" ("image/*") + optional
    /// "imageAudience" ("model" | "display", default "display"). The extractor removes the
    /// base64 payload from the persisted JSON so it is never serialized to providers as text,
    /// while keeping "mimeType", "width", "height", "savedTo" and "imageAudience" as metadata
    /// (the audience tells the model whether the image was actually sent to it) plus an
    /// "imageAttached" marker.
    /// </summary>
    public static class ToolResultMediaExtractor
    {
        /// <summary>
        /// Splits a tool-result object into a compact JSON body (no base64 image data) and a
        /// list of extracted images. Returns false when the result contains no image payload;
        /// <paramref name="compact"/> then references the original object unmodified.
        /// </summary>
        /// <param name="result">The tool-result JSON as produced by the tool.</param>
        /// <param name="compact">The result without base64 image data (new object; original untouched).</param>
        /// <param name="images">Extracted images; empty when none.</param>
        /// <returns>True when an image payload was extracted.</returns>
        public static bool TrySplit(JObject result, out JObject compact, out List<ToolResultImage> images)
        {
            images = new List<ToolResultImage>();

            if (result == null)
            {
                compact = null;
                return false;
            }

            var imageData = result["imageBase64"]?.Value<string>();
            var mimeType = result["mimeType"]?.Value<string>();

            if (string.IsNullOrEmpty(imageData) ||
                string.IsNullOrEmpty(mimeType) ||
                !mimeType.StartsWith("image/", StringComparison.OrdinalIgnoreCase))
            {
                compact = result;
                return false;
            }

            var audience = result["imageAudience"]?.Value<string>();
            var sendToModel = string.Equals(audience, "model", StringComparison.OrdinalIgnoreCase);

            images.Add(new ToolResultImage
            {
                ImageData = imageData,
                MimeType = mimeType,
                SendToModel = sendToModel,
                Width = result["width"]?.Value<int>(),
                Height = result["height"]?.Value<int>(),
            });

            compact = (JObject)result.DeepClone();
            compact.Remove("imageBase64");
            compact["imageAttached"] = true;

            return true;
        }
    }
}
