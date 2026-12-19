/*
 * SmartHopper Provider SDK
 * Copyright (c) 2024-2026 Marc Roca Musach + SmartHopper Community
 *
 * Licensed under the MIT License. See LICENSE in the repository root
 * for license information.
 */

using System;
using System.Collections.Generic;
using System.IO;
using System.Net.Http;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading;
using Newtonsoft.Json.Linq;
using SmartHopper.ProviderSdk.AICall.Core.Base;
using SmartHopper.ProviderSdk.AICall.Core.Requests;
using SmartHopper.ProviderSdk.AICall.Core.Returns;
using SmartHopper.ProviderSdk.AIProviders;
using SmartHopper.ProviderSdk.Streaming;

namespace SmartHopper.Providers.CustomApiSample
{
    public sealed partial class CustomApiSampleProvider
    {
        /// <inheritdoc/>
        protected override IStreamingAdapter CreateStreamingAdapter()
        {
            return new CustomApiSampleStreamingAdapter(this);
        }

        private sealed class CustomApiSampleStreamingAdapter : AIProviderStreamingAdapter, IStreamingAdapter
        {
            private readonly CustomApiSampleProvider provider;

            public CustomApiSampleStreamingAdapter(CustomApiSampleProvider provider)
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
                if (body["generationConfig"] is JObject generationConfig)
                {
                    generationConfig["stream"] = true;
                }

                using var client = this.CreateHttpClient(prepared.TimeoutSeconds);
                this.ApplyAuthentication(client, prepared.Authentication, this.provider.GetApiKey());

                using var httpRequest = new HttpRequestMessage(HttpMethod.Post, this.BuildFullUrl(prepared.Endpoint))
                {
                    Content = new StringContent(body.ToString(Newtonsoft.Json.Formatting.None), Encoding.UTF8, prepared.ContentType ?? "application/json"),
                };
                httpRequest.Headers.Accept.Clear();
                httpRequest.Headers.Accept.Add(new System.Net.Http.Headers.MediaTypeWithQualityHeaderValue("application/x-ndjson"));
                foreach (var header in prepared.Headers)
                {
                    httpRequest.Headers.TryAddWithoutValidation(header.Key, header.Value);
                }

                using var response = await this.SendForStreamAsync(client, httpRequest, cancellationToken).ConfigureAwait(false);
                if (!response.IsSuccessStatusCode)
                {
                    var errorBody = await response.Content.ReadAsStringAsync(cancellationToken).ConfigureAwait(false);
                    var error = new AIReturn();
                    error.CreateProviderError($"HTTP {(int)response.StatusCode}: {errorBody}", prepared);
                    yield return error;
                    yield break;
                }

                using var stream = await response.Content.ReadAsStreamAsync(cancellationToken).ConfigureAwait(false);
                using var reader = new StreamReader(stream, Encoding.UTF8);
                while (!cancellationToken.IsCancellationRequested)
                {
                    var line = await reader.ReadLineAsync(cancellationToken).ConfigureAwait(false);
                    if (line == null)
                    {
                        yield break;
                    }

                    if (string.IsNullOrWhiteSpace(line))
                    {
                        continue;
                    }

                    AIReturn? deltaReturn = null;
                    try
                    {
                        var decoded = this.provider.Decode(JObject.Parse(line));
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
                        // Ignore malformed keep-alive lines in this sample adapter.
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
