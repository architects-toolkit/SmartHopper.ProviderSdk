/*
 * SmartHopper Provider SDK
 * Copyright (c) 2024-2026 Marc Roca Musach + SmartHopper Community
 *
 * Licensed under the MIT License. See LICENSE in the repository root
 * for license information.
 */

using System;
using System.Security.Cryptography;
using System.Text;
namespace SmartHopper.ProviderSdk.AICall.Utilities
{
    /// <summary>
    /// Shared hashing utilities for generating consistent identifiers.
    /// </summary>
    public static class HashUtility
    {
        /// <summary>
        /// Computes a short (16 hex character) SHA256-based hash for stable key generation.
        /// Used for deduplication keys and stream identifiers across interactions.
        /// </summary>
        /// <param name="value">Input string to hash.</param>
        /// <returns>Lowercase 16-character hex substring of the SHA256 hash.</returns>
        public static string ComputeShortHash(string value)
        {
            var bytes = Encoding.UTF8.GetBytes(value ?? string.Empty);
            var hash = SHA256.HashData(bytes);
            return BitConverter.ToString(hash).Replace("-", string.Empty, StringComparison.Ordinal).ToLowerInvariant().Substring(0, 16);
        }
    }
}
