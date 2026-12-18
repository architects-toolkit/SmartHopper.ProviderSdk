/*
 * SmartHopper Provider SDK
 * Copyright (c) 2024-2026 Marc Roca Musach + SmartHopper Community
 *
 * Licensed under the MIT License. See LICENSE in the repository root
 * for license information.
 */

using System.Collections.Generic;
namespace SmartHopper.ProviderSdk.Hosting
{
    /// <summary>
    /// Surface that the SDK consumes to retrieve system-prompt context contributions
    /// from the host's context manager (Grasshopper canvas state, user preferences,
    /// document-scoped data, etc.).
    /// </summary>
    public interface IContextProviderHost
    {
        /// <summary>
        /// Resolve the active context bag for the given provider filter expression.
        /// Keys are provider/contributor identifiers and values are arbitrary text or
        /// JSON fragments to be embedded in the system prompt.
        /// </summary>
        /// <param name="providerFilter">Optional space-separated list of contributor ids
        /// to include. Pass null/empty to request the entire context bag.</param>
        IDictionary<string, string> GetCurrentContext(string providerFilter = null);
    }

    /// <summary>
    /// No-op context provider that returns an empty dictionary. Used when SDK code runs
    /// outside the SmartHopper host (e.g. unit tests).
    /// </summary>
    public sealed class NullContextProviderHost : IContextProviderHost
    {
        /// <inheritdoc />
        public IDictionary<string, string> GetCurrentContext(string providerFilter = null)
            => new Dictionary<string, string>();
    }
}
