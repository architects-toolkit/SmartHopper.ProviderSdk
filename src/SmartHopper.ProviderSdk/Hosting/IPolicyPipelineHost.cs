/*
 * SmartHopper Provider SDK
 * Copyright (c) 2024-2026 Marc Roca Musach + SmartHopper Community
 *
 * Licensed under the MIT License. See LICENSE in the repository root
 * for license information.
 */

using System.Threading;
using System.Threading.Tasks;
using SmartHopper.ProviderSdk.AICall.Core.Requests;
using SmartHopper.ProviderSdk.AICall.Core.Returns;
namespace SmartHopper.ProviderSdk.Hosting
{
    /// <summary>
    /// Surface that the SDK consumes to invoke the host's request and response policy
    /// pipeline. The SmartHopper host registers its <c>PolicyPipeline</c> with
    /// <see cref="ProviderSdkHost.PolicyPipeline"/> at startup so DTO-side execution paths
    /// can apply policies without referencing host orchestration types directly.
    /// </summary>
    public interface IPolicyPipelineHost
    {
        /// <summary>
        /// Apply all configured request-side policies to <paramref name="request"/>
        /// before it leaves the host.
        /// </summary>
        Task ApplyRequestPoliciesAsync(AIRequestCall request);

        /// <summary>
        /// Apply all configured response-side policies to <paramref name="response"/>
        /// after the provider returns.
        /// </summary>
        Task ApplyResponsePoliciesAsync(AIReturn response);

        /// <summary>
        /// Prepares the outbound execution view of <paramref name="request"/> for the
        /// resolved primary model: materialized media is validated against registered
        /// capabilities and, where configured, converted through the modality fallback
        /// chain. The returned <see cref="AIRequestPreparation"/> carries a detached
        /// execution copy; the canonical request and session evidence stay untouched.
        /// </summary>
        /// <param name="request">The canonical request to prepare.</param>
        /// <param name="cancellationToken">Cancellation token; helper calls honor it.</param>
        /// <returns>The preparation result; <see cref="AIRequestPreparation.HasBlockingErrors"/> must abort submission.</returns>
        Task<AIRequestPreparation> PrepareExecutionAsync(AIRequestCall request, CancellationToken cancellationToken = default);
    }

    /// <summary>
    /// Default no-op policy pipeline used when no host has been registered. Lets SDK
    /// code execute end-to-end in tests and stand-alone tools without any orchestration.
    /// </summary>
    public sealed class NullPolicyPipelineHost : IPolicyPipelineHost
    {
        /// <inheritdoc />
        public Task ApplyRequestPoliciesAsync(AIRequestCall request) => Task.CompletedTask;

        /// <inheritdoc />
        public Task ApplyResponsePoliciesAsync(AIReturn response) => Task.CompletedTask;

        /// <inheritdoc />
        public Task<AIRequestPreparation> PrepareExecutionAsync(AIRequestCall request, CancellationToken cancellationToken = default)
        {
            cancellationToken.ThrowIfCancellationRequested();

            // No host orchestration: return a safe execution copy with no fallback and
            // strict outgoing-image capability validation (unknown is not confirmed support).
            var preparation = new AIRequestPreparation(request?.CreateExecutionCopy());
            preparation.Messages.AddRange(AIRequestPreparation.ValidateOutboundModalities(preparation.Request));
            return Task.FromResult(preparation);
        }
    }
}
