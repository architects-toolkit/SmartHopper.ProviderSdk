/*
 * SmartHopper Provider SDK
 * Copyright (c) 2024-2026 Marc Roca Musach + SmartHopper Community
 *
 * Licensed under the MIT License. See LICENSE in the repository root
 * for license information.
 */

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Threading;
using Newtonsoft.Json.Linq;
using SmartHopper.ProviderSdk.AICall.Core.Base;
using SmartHopper.ProviderSdk.AICall.Core.Requests;
using SmartHopper.ProviderSdk.AICall.Core.Returns;
using SmartHopper.ProviderSdk.AIProviders;
using SmartHopper.ProviderSdk.Streaming;

namespace SmartHopper.Providers.OpenAICompatibleSample
{
    public sealed partial class OpenAICompatibleSampleProvider
    {
        /// <inheritdoc/>
        protected override IStreamingAdapter CreateStreamingAdapter()
        {
            return new OpenAICompatibleSampleStreamingAdapter(this);
        }

        private sealed class OpenAICompatibleSampleStreamingAdapter : AIProviderStreamingAdapter, IStreamingAdapter
        {
            private readonly OpenAICompatibleSampleProvider provider;

            public OpenAICompatibleSampleStreamingAdapter(OpenAICompatibleSampleProvider provider)
                : base(provider)
            {
                this.provider = provider;
            }

            /// <inheritdoc/>
            public async IAsyncEnumerable<AIReturn> StreamAsync(
                AIRequestCall request,
                StreamingOptions options,
                [EnumeratorCancellation] CancellationToken cancellationToken = default)
            {
                var prepared = await this.PrepareAsync(request, cancellationToken).ConfigureAwait(false);
                var encoded = prepared.EncodedRequestBody;
                if (string.IsNullOrWhiteSpace(encoded))
                {
                    var error = new AIReturn();
                    error.CreateProviderError("The provider encoder produced an empty request body.", prepared);
                    yield return error;
                    yield break;
                }

                var body = JObject.Parse(encoded);
                body["stream"] = true;

                using var client = this.CreateHttpClient(prepared.TimeoutSeconds);
                this.ApplyAuthentication(client, prepared.Authentication, this.provider.GetApiKey());

                using var httpRequest = this.CreateSsePost(this.BuildFullUrl(prepared.Endpoint), body.ToString(Newtonsoft.Json.Formatting.None), prepared.ContentType);
                foreach (var header in prepared.Headers)
                {
                    httpRequest.Headers.TryAddWithoutValidation(header.Key, header.Value);
                }

                using var response = await this.SendForStreamAsync(client, httpRequest, cancellationToken).ConfigureAwait(false);
                await foreach (var payload in this.ReadSseDataAsync(response, cancellationToken))
                {
                    AIReturn? deltaReturn = null;
                    try
                    {
                        var decoded = this.provider.Decode(JObject.Parse(payload));
                        if (decoded.Count > 0)
                        {
                            deltaReturn = new AIReturn
                            {
                                Request = prepared,
                                Status = AICallStatus.Streaming,
                            };
                            deltaReturn.CreateSuccess(decoded, prepared);
                            deltaReturn.Status = AICallStatus.Streaming;
                        }
                    }
                    catch (Newtonsoft.Json.JsonException)
                    {
                        // Ignore incomplete provider keep-alive or comment payloads.
                    }

                    if (deltaReturn != null)
                    {
                        yield return deltaReturn;
                    }
                }
            }
        }
    }
}
