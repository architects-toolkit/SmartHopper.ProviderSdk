/*
 * SmartHopper Provider SDK
 * Copyright (c) 2024-2026 Marc Roca Musach + SmartHopper Community
 *
 * Licensed under the MIT License. See LICENSE in the repository root
 * for license information.
 */

using System;
using System.Collections.Generic;

namespace SmartHopper.ProviderSdk.Logging
{
    /// <summary>
    /// Surface that SmartHopper code and providers use for log output without depending on Rhino's
    /// <c>RhinoApp.WriteLine</c> directly. The host registers an implementation that
    /// routes to its preferred logging sink.
    /// </summary>
    public interface ILogger
    {
        /// <summary>
        /// Gets a value indicating whether the given log level is enabled.
        /// </summary>
        bool IsEnabled(ProviderLogLevel level);

        /// <summary>
        /// Begins a logical operation scope with the specified state.
        /// </summary>
        /// <param name="state">Key/value state to associate with the scope.</param>
        /// <returns>A disposable that ends the scope when disposed.</returns>
        IDisposable BeginScope(IReadOnlyDictionary<string, object> state);

        /// <summary>
        /// Logs a message with the specified level and category.
        /// </summary>
        /// <param name="level">The severity of the message.</param>
        /// <param name="category">The logical source of the message (provider id, class name, or subsystem).</param>
        /// <param name="message">The message to log.</param>
        void Log(ProviderLogLevel level, string category, string message);

        /// <summary>
        /// Logs an exception with the specified category and optional context.
        /// </summary>
        /// <param name="category">The logical source of the exception.</param>
        /// <param name="exception">The exception to log.</param>
        /// <param name="context">Additional context about where the exception occurred.</param>
        void LogException(string category, Exception exception, string? context = null);
    }
}
