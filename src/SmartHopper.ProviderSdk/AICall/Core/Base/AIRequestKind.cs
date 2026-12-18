/*
 * SmartHopper Provider SDK
 * Copyright (c) 2024-2026 Marc Roca Musach + SmartHopper Community
 *
 * Licensed under the MIT License. See LICENSE in the repository root
 * for license information.
 */

namespace SmartHopper.ProviderSdk.AICall.Core.Base
{
    /// <summary>
    /// Distinguishes between normal generation requests and provider backoffice/metadata requests.
    /// </summary>
    public enum AIRequestKind
    {
        /// <summary>
        /// Default request kind for content generation and normal AI operations.
        /// </summary>
        Generation = 0,

        /// <summary>
        /// Backoffice or metadata request (e.g., /models). Model/body checks are bypassed.
        /// </summary>
        Backoffice = 1,
    }
}
