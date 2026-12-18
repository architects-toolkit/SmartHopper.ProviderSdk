/*
 * SmartHopper Provider SDK
 * Copyright (c) 2024-2026 Marc Roca Musach + SmartHopper Community
 *
 * Licensed under the MIT License. See LICENSE in the repository root
 * for license information.
 */

namespace SmartHopper.ProviderSdk.AIProviders
{
    /// <summary>
    /// Interface for AI provider factories.
    /// This interface is used by the provider discovery mechanism to create instances of providers and their settings.
    /// </summary>
    public interface IAIProviderFactory
    {
        /// <summary>
        /// Creates an instance of the AI provider.
        /// </summary>
        /// <returns>An instance of the AI provider.</returns>
        IAIProvider CreateProvider();

        /// <summary>
        /// Creates an instance of the AI provider settings.
        /// </summary>
        /// <returns>An instance of the AI provider settings.</returns>
        IAIProviderSettings CreateProviderSettings();
    }
}
