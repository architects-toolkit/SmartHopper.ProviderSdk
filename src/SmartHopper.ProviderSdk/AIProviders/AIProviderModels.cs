/*
 * SmartHopper Provider SDK
 * Copyright (c) 2024-2026 Marc Roca Musach + SmartHopper Community
 *
 * Licensed under the MIT License. See LICENSE in the repository root
 * for license information.
 */

using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using SmartHopper.ProviderSdk.AIModels;
namespace SmartHopper.ProviderSdk.AIProviders
{
    /// <summary>
    /// Base class for AI provider model metadata retrieval.
    /// </summary>
    public abstract class AIProviderModels : IAIProviderModels
    {
        // Avoid visible instance fields (CA1051): use a private backing field with a protected accessor.
        private readonly IAIProvider _provider;

        /// <summary>
        /// Gets the provider instance this model metadata retriever belongs to.
        /// </summary>
        protected IAIProvider Provider => this._provider;

        /// <summary>
        /// Initializes a new instance of the AIProviderModels.
        /// </summary>
        /// <param name="provider">The AI provider this model manager belongs to.</param>
        protected AIProviderModels(IAIProvider provider)
        {
            this._provider = provider ?? throw new ArgumentNullException(nameof(provider));
        }

        /// <inheritdoc/>
        public abstract Task<List<AIModelCapabilities>> RetrieveModels();

        /// <inheritdoc/>
        public virtual bool SupportsApiModels => false;

        /// <inheritdoc/>
        public virtual Task<List<string>> RetrieveApiModels()
        {
            return Task.FromResult(new List<string>());
        }
    }
}
