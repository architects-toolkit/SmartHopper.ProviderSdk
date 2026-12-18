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
    /// Provides access to the current logging scope context.
    /// </summary>
    public static class LogScopeContext
    {
        /// <summary>
        /// Gets the current active log scope.
        /// </summary>
        public static LogScope? Current => LogScope.Current;

        /// <summary>
        /// Begins a new scope with the specified state.
        /// </summary>
        public static IDisposable BeginScope(IReadOnlyDictionary<string, object> state)
            => LogScope.BeginScope(state);
    }
}
