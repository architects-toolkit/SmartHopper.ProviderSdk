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
    /// Generic logger bound to a specific type. The logger's category is derived from <typeparamref name="T"/>,
    /// so callers can emit messages without passing an explicit category string.
    /// </summary>
    /// <typeparam name="T">The type that identifies the logger's category.</typeparam>
    public interface ILogger<T>
    {
        /// <summary>
        /// Gets the category used for log messages emitted through this logger.
        /// </summary>
        string Category { get; }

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
        /// Logs a message with the specified level.
        /// </summary>
        /// <param name="level">The severity of the message.</param>
        /// <param name="message">The message to log.</param>
        void Log(ProviderLogLevel level, string message);

        /// <summary>
        /// Logs an exception.
        /// </summary>
        /// <param name="exception">The exception to log.</param>
        /// <param name="context">Additional context about where the exception occurred.</param>
        void LogException(Exception exception, string? context = null);

        /// <summary>
        /// Logs a trace message.
        /// </summary>
        /// <param name="message">The message to log.</param>
        void Trace(string message);

        /// <summary>
        /// Logs an informational message.
        /// </summary>
        /// <param name="message">The message to log.</param>
        void Info(string message);

        /// <summary>
        /// Logs a warning message.
        /// </summary>
        /// <param name="message">The message to log.</param>
        void Warning(string message);

        /// <summary>
        /// Logs an error message.
        /// </summary>
        /// <param name="message">The message to log.</param>
        void Error(string message);

        /// <summary>
        /// Logs an exception.
        /// </summary>
        /// <param name="exception">The exception to log.</param>
        /// <param name="context">Additional context about where the exception occurred.</param>
        void Exception(Exception exception, string? context = null);
    }
}
