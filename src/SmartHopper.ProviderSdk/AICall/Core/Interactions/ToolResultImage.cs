/*
 * SmartHopper Provider SDK
 * Copyright (c) 2024-2026 Marc Roca Musach + SmartHopper Community
 *
 * Licensed under the MIT License. See LICENSE in the repository root
 * for license information.
 */

namespace SmartHopper.ProviderSdk.AICall.Core.Interactions
{
    /// <summary>
    /// Image payload produced by a tool call. Carried by <see cref="AIInteractionToolResult.Images"/>
    /// so the image stays part of the tool result instead of being embedded as base64 text in the
    /// result JSON. Rendered inside the tool-result bubble in WebChat; emitted to providers only
    /// when <see cref="SendToModel"/> is true and the provider supports image input.
    /// </summary>
    public sealed record ToolResultImage
    {
        /// <summary>
        /// Gets the base64-encoded image data (no data-URI prefix).
        /// </summary>
        public string ImageData { get; init; }

        /// <summary>
        /// Gets the MIME type of the image (e.g. "image/png").
        /// </summary>
        public string MimeType { get; init; } = "image/png";

        /// <summary>
        /// Gets a value indicating whether provider codecs may emit this image as model-visible
        /// input. When false the image is display-only (WebChat render, MCP image block) and is
        /// never sent to the model.
        /// </summary>
        public bool SendToModel { get; init; }

        /// <summary>
        /// Gets a value indicating whether this image carries a model-visible payload —
        /// <see cref="SendToModel"/> is set and <see cref="ImageData"/> is present.
        /// Modality checks, codecs and fallback passes use this to skip display-only or
        /// empty images instead of re-implementing the predicate.
        /// </summary>
        public bool IsModelVisible => this.SendToModel && !string.IsNullOrEmpty(this.ImageData);

        /// <summary>
        /// Gets the image width in pixels, when known.
        /// </summary>
        public int? Width { get; init; }

        /// <summary>
        /// Gets the image height in pixels, when known.
        /// </summary>
        public int? Height { get; init; }

        /// <summary>
        /// Gets the provenance of this image inside a source document, when known.
        /// Associates the tool-produced image with its page/figure so visual evidence
        /// can be converted to text without losing attribution.
        /// </summary>
        public SourceContentReference SourceReference { get; init; }
    }
}
