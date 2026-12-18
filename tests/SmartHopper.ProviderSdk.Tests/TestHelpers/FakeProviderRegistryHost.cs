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
    using SmartHopper.ProviderSdk.AIProviders;
    using SmartHopper.ProviderSdk.Hosting;
    using SmartHopper.ProviderSdk.Settings;

    /// <summary>
    /// Test registry that returns a configurable provider and an empty settings descriptor set.
    /// </summary>
    public sealed class FakeProviderRegistryHost : IProviderRegistryHost
    {
        private readonly AIProvider provider;

        /// <summary>
        /// Initializes a new instance of the <see cref="FakeProviderRegistryHost"/> class.
        /// </summary>
        /// <param name="provider">The provider to return for lookups.</param>
        public FakeProviderRegistryHost(AIProvider provider)
        {
            this.provider = provider;
        }

        /// <inheritdoc />
        public IAIProvider GetProvider(string providerName)
        {
            return this.provider;
        }

        /// <inheritdoc />
        public IAIProviderSettings GetProviderSettings(string providerName)
        {
            return new EmptyProviderSettings();
        }

        private sealed class EmptyProviderSettings : IAIProviderSettings
        {
            public bool EnableStreaming => true;

            public IEnumerable<SettingDescriptor> GetSettingDescriptors()
            {
                return new List<SettingDescriptor>();
            }

            public bool ValidateSettings(Dictionary<string, object> settings)
            {
                return true;
            }
        }
    }
}
