/*
 * SmartHopper Provider SDK
 * Copyright (c) 2024-2026 Marc Roca Musach + SmartHopper Community
 *
 * Licensed under the MIT License. See LICENSE in the repository root
 * for license information.
 */

using System;
using System.Collections;
using System.Text;

namespace SmartHopper.ProviderSdk.Logging
{
    /// <summary>
    /// Formats exceptions for log output, including the message, data dictionary,
    /// stack trace, and all inner exceptions.
    /// </summary>
    public static class SmartHopperLogExceptionFormatter
    {
        /// <summary>
        /// Formats the exception as a multi-line log message with optional context.
        /// </summary>
        /// <param name="exception">The exception to format.</param>
        /// <param name="context">Optional context describing where the exception occurred.</param>
        /// <returns>A formatted exception message.</returns>
        public static string FormatException(Exception exception, string? context = null)
        {
            if (exception == null)
            {
                return string.IsNullOrEmpty(context) ? "No exception provided" : $"{context}: No exception provided";
            }

            var sb = new StringBuilder();
            var prefix = string.IsNullOrEmpty(context) ? string.Empty : context + ": ";
            AppendException(sb, exception, prefix, 0);
            return sb.ToString();
        }

        private static void AppendException(StringBuilder sb, Exception exception, string prefix, int depth)
        {
            var indent = new string(' ', depth * 2);

            sb.AppendLine($"{indent}{prefix}{exception.GetType().FullName}: {exception.Message}");

            if (exception.Data != null && exception.Data.Count > 0)
            {
                sb.AppendLine($"{indent}Data:");
                foreach (DictionaryEntry entry in exception.Data)
                {
                    var key = entry.Key?.ToString() ?? "null";
                    var value = entry.Value?.ToString() ?? "null";
                    sb.AppendLine($"{indent}  {key}={value}");
                }
            }

            if (!string.IsNullOrWhiteSpace(exception.StackTrace))
            {
                sb.AppendLine($"{indent}StackTrace:");
                var lines = exception.StackTrace.Split(new[] { Environment.NewLine }, StringSplitOptions.None);
                foreach (var line in lines)
                {
                    if (!string.IsNullOrWhiteSpace(line))
                    {
                        sb.AppendLine($"{indent}  {line.Trim()}");
                    }
                }
            }

            if (exception.InnerException != null)
            {
                sb.AppendLine($"{indent}Inner exception:");
                AppendException(sb, exception.InnerException, string.Empty, depth + 1);
            }
        }
    }
}
