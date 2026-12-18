/*
 * SmartHopper Provider SDK
 * Copyright (c) 2024-2026 Marc Roca Musach + SmartHopper Community
 *
 * Licensed under the MIT License. See LICENSE in the repository root
 * for license information.
 */

using System.Net.Http;
namespace SmartHopper.ProviderSdk.AIProviders
{
    /// <summary>
    /// Exception thrown by streaming adapters when the provider returns a non-success HTTP status,
    /// carrying the classification (network-like vs provider error) so callers can build a structured
    /// <c>AIReturn</c> with the appropriate severity.
    /// Inherits <see cref="HttpRequestException"/> for backwards compatibility with existing
    /// <c>catch (HttpRequestException)</c> blocks.
    /// </summary>
    public sealed class ProviderHttpStatusException : HttpRequestException
    {
        /// <summary>
        /// Gets the HTTP status code returned by the provider.
        /// </summary>
        public int StatusCode { get; }

        /// <summary>
        /// Gets a value indicating whether the error should be classified as a network-like
        /// (transient/connectivity) error rather than a provider error (client-side misuse).
        /// </summary>
        public bool IsNetworkLike { get; }

        /// <summary>
        /// Initializes a new instance of the <see cref="ProviderHttpStatusException"/> class.
        /// </summary>
        /// <param name="statusCode">HTTP status code.</param>
        /// <param name="isNetworkLike">Whether the error is network-like.</param>
        /// <param name="message">Pre-formatted, user-facing error message.</param>
        public ProviderHttpStatusException(int statusCode, bool isNetworkLike, string message)
            : base(message)
        {
            this.StatusCode = statusCode;
            this.IsNetworkLike = isNetworkLike;
        }
    }
}
