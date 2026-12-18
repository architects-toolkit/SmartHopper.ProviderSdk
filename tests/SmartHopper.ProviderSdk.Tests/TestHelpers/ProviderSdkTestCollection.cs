/*
 * SmartHopper Provider SDK
 * Copyright (c) 2024-2026 Marc Roca Musach + SmartHopper Community
 *
 * Licensed under the MIT License. See LICENSE in the repository root
 * for license information.
 */

namespace SmartHopper.ProviderSdk.Tests.TestHelpers
{
    using System.Diagnostics.CodeAnalysis;
    using Xunit;

    /// <summary>
    /// XUnit collection that disables parallelization across all Provider SDK tests
    /// so that global mutable state such as <see cref="AIModelCapabilityRegistry"/>
    /// can be reset safely between tests.
    /// </summary>
    [CollectionDefinition("ProviderSdk", DisableParallelization = true)]
    [SuppressMessage("Naming", "CA1711", Justification = "Type is an xUnit collection definition.")]
    public class ProviderSdkTestCollection : ICollectionFixture<object>
    {
    }
}
