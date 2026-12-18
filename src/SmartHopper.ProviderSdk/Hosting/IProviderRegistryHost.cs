/*
 * SmartHopper Provider SDK
 * Copyright (c) 2024-2026 Marc Roca Musach + SmartHopper Community
 *
 * Licensed under the MIT License. See LICENSE in the repository root
 * for license information.
 */

using SmartHopper.ProviderSdk.AIProviders;
namespace SmartHopper.ProviderSdk.Hosting
{
    /// <summary>
    /// Surface that the SDK consumes to look up provider instances and their settings
    /// objects without depending on the host's <c>ProviderManager</c>. The SmartHopper
    /// host registers a real implementation with <see cref="ProviderSdkHost.ProviderRegistry"/>.
    /// </summary>
    public interface IProviderRegistryHost
    {
        /// <summary>
        /// Resolve a registered provider by name, or null if the host has not loaded one.
        /// </summary>
        IAIProvider GetProvider(string providerName);

        /// <summary>
        /// Resolve the live <see cref="IAIProviderSettings"/> bound to the named provider, or
        /// null when the provider is not registered.
        /// </summary>
        IAIProviderSettings GetProviderSettings(string providerName);

        /// <summary>
        /// Enumerate the registered providers (configured and trusted by the host).
        /// Default empty when the host does not expose enumeration.
        /// </summary>
        System.Collections.Generic.IEnumerable<IAIProvider> GetProviders()
            => System.Linq.Enumerable.Empty<IAIProvider>();
    }

    /// <summary>
    /// Null implementation that always returns <c>null</c>. Used when SDK code runs
    /// outside a host (for example, unit tests covering pure DTO behavior).
    /// </summary>
    public sealed class NullProviderRegistryHost : IProviderRegistryHost
    {
        /// <inheritdoc />
        public IAIProvider GetProvider(string providerName) => null;

        /// <inheritdoc />
        public IAIProviderSettings GetProviderSettings(string providerName) => null;
    }
}
