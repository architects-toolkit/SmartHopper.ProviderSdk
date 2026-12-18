/*
 * SmartHopper Provider SDK
 * Copyright (c) 2024-2026 Marc Roca Musach + SmartHopper Community
 *
 * Licensed under the MIT License. See LICENSE in the repository root
 * for license information.
 */

using System;
using System.Collections.Generic;
using System.Net.Http;
namespace SmartHopper.ProviderSdk.Utils
{
    /// <summary>
    /// Shared helper for applying request-scoped HTTP headers consistently across
    /// streaming and non-streaming provider calls.
    /// </summary>
    public static class HttpHeadersHelper
    {
        /// <summary>
        /// Applies additional request-scoped headers to the HttpClient.
        /// Reserved headers are excluded and applied via authentication helpers: 'Authorization', 'x-api-key'.
        /// </summary>
        /// <param name="client">Target HttpClient.</param>
        /// <param name="headers">Headers to apply.</param>
        public static void ApplyExtraHeaders(HttpClient client, IDictionary<string, string> headers)
        {
            if (client == null) throw new ArgumentNullException(nameof(client));
            if (headers == null || headers.Count == 0) return;

            foreach (var kv in headers)
            {
                if (string.Equals(kv.Key, "Authorization", StringComparison.OrdinalIgnoreCase)) continue;
                if (string.Equals(kv.Key, "x-api-key", StringComparison.OrdinalIgnoreCase)) continue;
                try
                {
                    client.DefaultRequestHeaders.TryAddWithoutValidation(kv.Key, kv.Value ?? string.Empty);
                }
                catch
                {
                    // Ignore per-header errors to keep calls resilient.
                }
            }
        }
    }
}
