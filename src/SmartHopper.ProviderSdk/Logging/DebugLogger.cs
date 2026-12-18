/*
 * SmartHopper Provider SDK
 * Copyright (c) 2024-2026 Marc Roca Musach + SmartHopper Community
 *
 * Licensed under the MIT License. See LICENSE in the repository root
 * for license information.
 */

using System;
using System.Collections.Generic;
using System.Diagnostics;

using SmartHopper.ProviderSdk.Logging;
namespace SmartHopper.ProviderSdk.Logging
{
    /// <summary>
    /// Default logger that writes to <see cref="Debug"/> and ignores scopes. Suitable for tests and for
    /// stand-alone tooling that does not have a richer sink available.
    /// </summary>
    public sealed class DebugLogger : ILogger
    {
        /// <inheritdoc />
        public bool IsEnabled(ProviderLogLevel level) => true;

        /// <inheritdoc />
        public IDisposable BeginScope(IReadOnlyDictionary<string, object> state) => NullScope.Instance;

        /// <inheritdoc />
        public void Log(ProviderLogLevel level, string category, string message)
        {
            var scrubbed = SmartHopperLogScrubber.Scrub(message);

            // Write directly to Debug output — this logger sits below the
            // Logger.For facade (it is the default ProviderSdkHost.Logger), so
            // logging through the facade would recurse into itself forever.
            Debug.WriteLine($"[{level}][{category}] {scrubbed}");
        }

        /// <inheritdoc />
        public void LogException(string category, Exception exception, string? context = null)
        {
            if (exception == null)
            {
                return;
            }

            var message = SmartHopperLogExceptionFormatter.FormatException(exception, context);
            this.Log(ProviderLogLevel.Error, category, message);
        }
    }
}
