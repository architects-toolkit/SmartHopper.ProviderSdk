/*
 * SmartHopper Provider SDK
 * Copyright (c) 2024-2026 Marc Roca Musach + SmartHopper Community
 *
 * Licensed under the MIT License. See LICENSE in the repository root
 * for license information.
 */

namespace SmartHopper.ProviderSdk.Tests.TestHelpers
{
    using System.Collections.Generic;
    using System.Threading.Tasks;
    using SmartHopper.ProviderSdk.AIModels;

    /// <summary>
    /// In-memory model metadata source used by <see cref="FakeAIProvider"/>.
    /// </summary>
    public sealed class FakeProviderModels : IAIProviderModels
    {
        /// <inheritdoc />
        public Task<List<AIModelCapabilities>> RetrieveModels()
        {
            return Task.FromResult(new List<AIModelCapabilities>
            {
                new AIModelCapabilities
                {
                    Provider = FakeAIProvider.ProviderName,
                    Model = "fake-model",
                    Capabilities = AICapability.Text2Text,
                    Default = AICapability.Text2Text,
                },
            });
        }

        /// <inheritdoc />
        public bool SupportsApiModels => true;

        /// <inheritdoc />
        public Task<List<string>> RetrieveApiModels()
        {
            return Task.FromResult(new List<string> { "fake-model" });
        }
    }
}
