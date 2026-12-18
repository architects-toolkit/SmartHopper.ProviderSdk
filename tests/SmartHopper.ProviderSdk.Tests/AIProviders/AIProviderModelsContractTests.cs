/*
 * SmartHopper Provider SDK
 * Copyright (c) 2024-2026 Marc Roca Musach + SmartHopper Community
 *
 * Licensed under the MIT License. See LICENSE in the repository root
 * for license information.
 */

namespace SmartHopper.ProviderSdk.Tests.AIProviders
{
    using System.Collections.Generic;
    using System.Threading.Tasks;
    using SmartHopper.ProviderSdk.AIModels;
    using SmartHopper.ProviderSdk.AIProviders;
    using SmartHopper.ProviderSdk.Tests.TestHelpers;
    using Xunit;

    /// <summary>
    /// Contract tests for <see cref="IAIProviderModels.SupportsApiModels"/>: providers
    /// without a live models API declare so explicitly instead of signalling failure
    /// through an empty <see cref="IAIProviderModels.RetrieveApiModels"/> result.
    /// </summary>
    [Collection("ProviderSdk")]
    public sealed class AIProviderModelsContractTests
    {
#if NET7_WINDOWS
        private const string PlatformSuffix = " [Windows]";
#else
        private const string PlatformSuffix = " [Core]";
#endif

        [Fact(DisplayName = nameof(Base_SupportsApiModels_DefaultsFalse) + PlatformSuffix)]
        public void Base_SupportsApiModels_DefaultsFalse()
        {
            var models = new NoApiProviderModels(new FakeAIProvider());

            Assert.False(models.SupportsApiModels);
        }

        [Fact(DisplayName = nameof(Base_RetrieveApiModels_ReturnsEmpty) + PlatformSuffix)]
        public async Task Base_RetrieveApiModels_ReturnsEmpty()
        {
            var models = new NoApiProviderModels(new FakeAIProvider());

            var result = await models.RetrieveApiModels();

            Assert.NotNull(result);
            Assert.Empty(result);
        }

        [Fact(DisplayName = nameof(Fake_SupportsApiModels_OptsIn) + PlatformSuffix)]
        public void Fake_SupportsApiModels_OptsIn()
        {
            var models = new FakeProviderModels();

            Assert.True(models.SupportsApiModels);
        }

        /// <summary>
        /// Minimal concrete <see cref="AIProviderModels"/> that keeps the base behavior,
        /// standing in for providers without a live models API (e.g. Ollama, LocalAI).
        /// </summary>
        private sealed class NoApiProviderModels : AIProviderModels
        {
            public NoApiProviderModels(FakeAIProvider provider)
                : base(provider)
            {
            }

            public override Task<List<AIModelCapabilities>> RetrieveModels()
            {
                return Task.FromResult(new List<AIModelCapabilities>());
            }
        }
    }
}
