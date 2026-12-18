/*
 * SmartHopper Provider SDK
 * Copyright (c) 2024-2026 Marc Roca Musach + SmartHopper Community
 *
 * Licensed under the MIT License. See LICENSE in the repository root
 * for license information.
 */

namespace SmartHopper.ProviderSdk.Hosting
{
    /// <summary>
    /// Provider integrity check mode defining how verification failures are handled by
    /// the host trust pipeline. Lives in the SDK so that DTOs in SDK code paths can
    /// reason about it without depending on the SmartHopper host.
    /// </summary>
    public enum ProviderIntegrityCheckMode
    {
        /// <summary>
        /// Strict mode: blocks providers on hash mismatch, unavailable hash repository,
        /// and unknown providers (not present in the official manifest).
        /// </summary>
        Strict,

        /// <summary>
        /// Hard mode: blocks providers on hash mismatch and unknown providers, but
        /// allows loading when the hash repository is unreachable.
        /// </summary>
        Hard,

        /// <summary>
        /// Soft mode: surfaces warnings rather than blocking. Best suited for
        /// development and third-party providers.
        /// </summary>
        Soft,
    }
}
