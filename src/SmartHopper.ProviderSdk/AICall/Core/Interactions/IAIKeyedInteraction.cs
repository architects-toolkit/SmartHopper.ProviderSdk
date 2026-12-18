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
    /// Provides stable identity keys for chat rendering logic.
    /// Implement on interaction types to avoid type-specific switches in UI observers.
    /// </summary>
    public interface IAIKeyedInteraction
    {
        /// <summary>
        /// Gets a stable stream grouping key for this interaction.
        /// Interactions with the same key will be coalesced during streaming (e.g., assistant text).
        /// </summary>
        /// <returns>Stream group key.</returns>
        string GetStreamKey();

        /// <summary>
        /// Gets a stable de-duplication key for this interaction.
        /// Used to prevent re-adding the same logical item to the UI.
        /// </summary>
        /// <returns>De-duplication key.</returns>
        string GetDedupKey();
    }
}
