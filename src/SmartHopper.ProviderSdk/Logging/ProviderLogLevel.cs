/*
 * SmartHopper Provider SDK
 * Copyright (c) 2024-2026 Marc Roca Musach + SmartHopper Community
 *
 * Licensed under the MIT License. See LICENSE in the repository root
 * for license information.
 */

namespace SmartHopper.ProviderSdk.Logging
{
    /// <summary>
    /// Severity classification for log messages emitted from SDK code.
    /// </summary>
    public enum ProviderLogLevel
    {
        /// <summary>Verbose tracing useful only when debugging.</summary>
        Trace,

        /// <summary>Routine informational messages.</summary>
        Info,

        /// <summary>Recoverable anomalies the user should know about.</summary>
        Warning,

        /// <summary>Unrecoverable failures within a single call or operation.</summary>
        Error,
    }
}
