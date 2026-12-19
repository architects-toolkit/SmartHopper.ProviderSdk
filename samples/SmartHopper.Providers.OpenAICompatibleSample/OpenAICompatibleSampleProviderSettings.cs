/*
 * SmartHopper Provider SDK
 * Copyright (c) 2024-2026 Marc Roca Musach + SmartHopper Community
 *
 * Licensed under the MIT License. See LICENSE in the repository root
 * for license information.
 */

using System;
using System.Collections.Generic;
using SmartHopper.ProviderSdk.AIProviders;
using SmartHopper.ProviderSdk.Settings;

namespace SmartHopper.Providers.OpenAICompatibleSample
{
    /// <summary>Settings surface for the OpenAI-compatible sample provider.</summary>
    public sealed class OpenAICompatibleSampleProviderSettings : AIProviderSettings
    {
        public OpenAICompatibleSampleProviderSettings(IAIProvider provider)
            : base(provider)
        {
        }

        /// <inheritdoc/>
        public override IEnumerable<SettingDescriptor> GetSettingDescriptors()
        {
            return new[]
            {
                new SettingDescriptor
                {
                    Name = "ApiKey",
                    Type = typeof(string),
                    DefaultValue = string.Empty,
                    IsSecret = true,
                    DisplayName = "API Key",
                    Section = "Connection",
                    Description = "Bearer credential for the OpenAI-compatible API. Stored by the host secret store; never place it in request headers manually.",
                },
                new SettingDescriptor
                {
                    Name = "BaseUrl",
                    Type = typeof(string),
                    DefaultValue = OpenAICompatibleSampleProvider.DefaultBaseUrl,
                    DisplayName = "Base URL",
                    Section = "Connection",
                    Description = "OpenAI-compatible API root, for example https://api.openai.com/v1, https://openrouter.ai/api/v1, or a local LiteLLM/vLLM endpoint.",
                },
                new SettingDescriptor
                {
                    Name = "Model",
                    Type = typeof(string),
                    DefaultValue = "sample-chat",
                    DisplayName = "Model",
                    Section = "Model Settings",
                    Description = "Concrete provider model identifier used when a request does not override it.",
                },
                new SettingDescriptor
                {
                    Name = "EnableStreaming",
                    Type = typeof(bool),
                    DefaultValue = true,
                    DisplayName = "Enable Streaming",
                    Section = "Model Settings",
                    Description = "Use server-sent events for incremental chat responses when the service supports stream=true.",
                },
                new SettingDescriptor
                {
                    Name = "MaxTokens",
                    Type = typeof(int),
                    DefaultValue = 0,
                    DisplayName = "Max Tokens",
                    Section = "Model Settings",
                    Description = "Maximum completion tokens. Use 0 to omit the cap.",
                },
                new SettingDescriptor
                {
                    Name = "Temperature",
                    Type = typeof(double),
                    DefaultValue = 0.7,
                    DisplayName = "Temperature",
                    Section = "Model Settings",
                    Description = "Sampling temperature between 0.0 and 2.0.",
                },
            };
        }

        /// <inheritdoc/>
        public override bool ValidateSettings(Dictionary<string, object> settings)
        {
            if (settings == null)
            {
                return false;
            }

            if (settings.TryGetValue("BaseUrl", out var baseUrlObj)
                && !string.IsNullOrWhiteSpace(baseUrlObj?.ToString())
                && (!Uri.TryCreate(baseUrlObj.ToString(), UriKind.Absolute, out var uri)
                    || (uri.Scheme != Uri.UriSchemeHttp && uri.Scheme != Uri.UriSchemeHttps)))
            {
                this.ReportSettingsValidationError("Base URL must be an absolute HTTP or HTTPS URL.");
                return false;
            }

            return this.ValidateMaxTokens(settings, reportError: true)
                && this.ValidateTemperature(settings, reportError: true);
        }
    }
}
