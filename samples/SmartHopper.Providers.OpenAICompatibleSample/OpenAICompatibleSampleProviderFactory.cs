/*
 * SmartHopper Provider SDK
 * Copyright (c) 2024-2026 Marc Roca Musach + SmartHopper Community
 *
 * Licensed under the MIT License. See LICENSE in the repository root
 * for license information.
 */

using SmartHopper.ProviderSdk.AIProviders;

namespace SmartHopper.Providers.OpenAICompatibleSample
{
    /// <summary>Factory discovered by SmartHopper's provider loader.</summary>
    public sealed class OpenAICompatibleSampleProviderFactory : IAIProviderFactory
    {
        /// <inheritdoc/>
        public IAIProvider CreateProvider() => OpenAICompatibleSampleProvider.Instance;

        /// <inheritdoc/>
        public IAIProviderSettings CreateProviderSettings() => new OpenAICompatibleSampleProviderSettings(OpenAICompatibleSampleProvider.Instance);
    }
}
