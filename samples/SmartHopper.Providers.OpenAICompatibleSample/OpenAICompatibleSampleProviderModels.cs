/*
 * SmartHopper Provider SDK
 * Copyright (c) 2024-2026 Marc Roca Musach + SmartHopper Community
 *
 * Licensed under the MIT License. See LICENSE in the repository root
 * for license information.
 */

using System.Collections.Generic;
using System.Threading.Tasks;
using SmartHopper.ProviderSdk.AIModels;
using SmartHopper.ProviderSdk.AIProviders;

namespace SmartHopper.Providers.OpenAICompatibleSample
{
    /// <summary>Static model catalogue for the OpenAI-compatible sample.</summary>
    public sealed class OpenAICompatibleSampleProviderModels : AIProviderModels
    {
        public OpenAICompatibleSampleProviderModels(IAIProvider provider)
            : base(provider)
        {
        }

        /// <inheritdoc/>
        public override Task<List<AIModelCapabilities>> RetrieveModels()
        {
            var provider = this.Provider.Name.ToLowerInvariant();
            return Task.FromResult(new List<AIModelCapabilities>
            {
                new AIModelCapabilities
                {
                    Provider = provider,
                    Model = "sample-chat",
                    Capabilities = AICapability.TextInput | AICapability.TextOutput | AICapability.FunctionCalling | AICapability.JsonOutput,
                    Default = AICapability.Text2Text | AICapability.ToolChat | AICapability.Text2Json,
                    SupportsStreaming = true,
                    SupportsBatch = true,
                    Verified = false,
                    Rank = 100,
                    ContextLimit = 128000,
                },
                new AIModelCapabilities
                {
                    Provider = provider,
                    Model = "sample-vision",
                    Capabilities = AICapability.TextInput | AICapability.ImageInput | AICapability.TextOutput | AICapability.FunctionCalling,
                    Default = AICapability.Image2Text,
                    SupportsStreaming = true,
                    Verified = false,
                    Rank = 90,
                    ContextLimit = 128000,
                },
            });
        }
    }
}
