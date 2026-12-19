/*
 * SmartHopper Provider SDK
 * Copyright (c) 2024-2026 Marc Roca Musach + SmartHopper Community
 *
 * Licensed under the MIT License. See LICENSE in the repository root
 * for license information.
 */

namespace SmartHopper.ProviderSdk.Tests.Metadata
{
    using System;
    using SmartHopper.ProviderSdk.Metadata;
    using Xunit;

    /// <summary>
    /// Verifies the binary assembly-version policy used for provider compatibility.
    /// </summary>
    [Collection("ProviderSdk")]
    public class SdkAssemblyVersioningTests
    {
#if NET7_WINDOWS
        private const string PlatformSuffix = " [Windows]";
#else
        private const string PlatformSuffix = " [Core]";
#endif

        [Fact(DisplayName = nameof(SdkAssemblyVersion_UsesStableContractMajor) + PlatformSuffix)]
        public void SdkAssemblyVersion_UsesStableContractMajor()
        {
            var contractVersion = new Version(SdkCompatibility.HostSdkVersion.Split('-', '+')[0]);
            var assemblyVersion = typeof(SdkCompatibility).Assembly.GetName().Version;

            Assert.NotNull(assemblyVersion);
            Assert.Equal(contractVersion.Major, assemblyVersion!.Major);
            Assert.Equal(0, assemblyVersion.Minor);
            Assert.Equal(0, assemblyVersion.Build);
        }
    }
}
