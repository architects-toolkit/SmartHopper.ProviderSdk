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
    /// Defines how an interaction should be rendered into the WebChat HTML.
    /// Implement this on interaction types to eliminate type switches in renderers.
    /// </summary>
    public interface IAIRenderInteraction
    {
        /// <summary>
        /// Gets the CSS role class to use for the message container (e.g., "assistant", "user", "tool", "error").
        /// </summary>
        /// <returns>Role CSS class name.</returns>
        string GetRoleClassForRender();

        /// <summary>
        /// Gets the display name (header label) for the message, e.g., "Assistant", "Tool Call: name".
        /// </summary>
        /// <returns>Display label.</returns>
        string GetDisplayNameForRender();

        /// <summary>
        /// Gets the raw markdown content to render in the message body.
        /// This will be converted to HTML by the ChatResourceManager.
        /// </summary>
        /// <returns>Markdown content string.</returns>
        string GetRawContentForRender();

        /// <summary>
        /// Gets the raw reasoning content (optionally wrapped in &lt;think&gt; tags) to render
        /// in a collapsible reasoning panel above the answer. Return empty string to omit.
        /// </summary>
        /// <returns>Reasoning content string or empty.</returns>
        string GetRawReasoningForRender();
    }
}
