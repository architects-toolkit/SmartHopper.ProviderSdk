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
    /// Interaction that is stored, rendered and persisted with its own type, but is sent to
    /// AI providers as plain user-side text. Providers obtain that text through
    /// <see cref="InteractionModelProjection"/>, so new projected interaction types need no
    /// provider-specific encoding.
    /// </summary>
    public interface IAIModelProjectedInteraction
    {
        /// <summary>
        /// Gets the text that represents this interaction in the model conversation.
        /// </summary>
        /// <returns>The model-facing text, or an empty string to omit the interaction.</returns>
        string GetModelContent();
    }
}
