/*
 * SmartHopper Provider SDK
 * Copyright (c) 2024-2026 Marc Roca Musach + SmartHopper Community
 *
 * Licensed under the MIT License. See LICENSE in the repository root
 * for license information.
 */

namespace SmartHopper.ProviderSdk.AICall.Core
{
    /// <summary>
    /// Centralized timeout defaults and bounds for AI request, tool, and provider HTTP layers.
    /// </summary>
    /// <remarks>
    /// Resolution chain (highest to lowest priority):
    /// <list type="number">
    ///   <item><description>Explicit per-request value on <c>AIRequestBase.TimeoutSeconds</c>.</description></item>
    ///   <item><description><c>RequestTimeoutPolicy</c> reads <c>Global.TimeoutSeconds</c> from <c>SmartHopperSettings</c>.</description></item>
    ///   <item><description><see cref="DefaultTimeoutSeconds"/> (this class) as the final safety-net fallback when the policy is bypassed.</description></item>
    /// </list>
    /// All layers (provider HTTP calls, batch HTTP calls, tool execution) share <see cref="DefaultTimeoutSeconds"/>
    /// to keep behavior consistent if the policy pipeline does not run.
    /// </remarks>
    public static class TimeoutDefaults
    {
        /// <summary>
        /// Default fallback timeout in seconds when neither an explicit per-request value
        /// nor a settings-based value is available.
        /// </summary>
        public const int DefaultTimeoutSeconds = 300;

        /// <summary>Minimum allowed timeout in seconds.</summary>
        public const int MinTimeoutSeconds = 1;

        /// <summary>Maximum allowed timeout in seconds (10 minutes guard).</summary>
        public const int MaxTimeoutSeconds = 600;
    }
}
