/*
 * SmartHopper Provider SDK
 * Copyright (c) 2024-2026 Marc Roca Musach + SmartHopper Community
 *
 * Licensed under the MIT License. See LICENSE in the repository root
 * for license information.
 */

using System;

namespace SmartHopper.ProviderSdk.Logging
{
    /// <summary>
    /// An <see cref="IDisposable"/> that does nothing. Returned by loggers when scope creation is not supported.
    /// </summary>
    public sealed class NullScope : IDisposable
    {
        /// <summary>
        /// Singleton no-op scope instance.
        /// </summary>
        public static readonly IDisposable Instance = new NullScope();

        private NullScope()
        {
        }

        /// <inheritdoc />
        public void Dispose()
        {
        }
    }
}
