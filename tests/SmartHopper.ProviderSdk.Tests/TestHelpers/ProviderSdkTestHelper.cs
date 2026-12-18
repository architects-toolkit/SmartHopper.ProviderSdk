/*
 * SmartHopper Provider SDK
 * Copyright (c) 2024-2026 Marc Roca Musach + SmartHopper Community
 *
 * Licensed under the MIT License. See LICENSE in the repository root
 * for license information.
 */

namespace SmartHopper.ProviderSdk.Tests.TestHelpers
{
    using SmartHopper.ProviderSdk.AIModels;

    /// <summary>
    /// Shared helpers for Provider SDK tests.
    /// </summary>
    public static class ProviderSdkTestHelper
    {
        /// <summary>
        /// Clears the singleton <see cref="AIModelCapabilityRegistry.Instance"/> model dictionary.
        /// Call this at the start of tests that register or inspect capabilities.
        /// </summary>
        public static void ResetCapabilityRegistry()
        {
            AIModelCapabilityRegistry.Instance.Models.Clear();
        }
    }
}
