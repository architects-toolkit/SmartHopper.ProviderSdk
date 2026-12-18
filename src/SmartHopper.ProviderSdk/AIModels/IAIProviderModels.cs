/*
 * SmartHopper Provider SDK
 * Copyright (c) 2024-2026 Marc Roca Musach + SmartHopper Community
 *
 * Licensed under the MIT License. See LICENSE in the repository root
 * for license information.
 */

using System.Collections.Generic;
using System.Threading.Tasks;
namespace SmartHopper.ProviderSdk.AIModels
{
    /// <summary>
    /// Interface for AI provider model metadata retrieval.
    /// Providers must return concrete models (no wildcards) with full metadata.
    /// </summary>
    public interface IAIProviderModels
    {
        /// <summary>
        /// Retrieves locally defined models with full metadata for this provider.
        /// </summary>
        /// <returns>List of model capability records.</returns>
        Task<List<AIModelCapabilities>> RetrieveModels();

        /// <summary>
        /// Gets whether the provider exposes a live API model listing via
        /// <see cref="RetrieveApiModels"/>. When <see langword="false"/>,
        /// <see cref="RetrieveApiModels"/> returns an empty list and callers
        /// should treat <see cref="RetrieveModels"/> (the registered model
        /// list) as the canonical source rather than a degraded fallback.
        /// </summary>
        bool SupportsApiModels { get; }

        /// <summary>
        /// Retrieves api list of models
        /// </summary>
        /// <returns>List of available model names.</returns>
        Task<List<string>> RetrieveApiModels();
    }
}
