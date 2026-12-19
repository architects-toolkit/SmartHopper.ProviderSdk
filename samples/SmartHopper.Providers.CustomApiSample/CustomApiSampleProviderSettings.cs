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

namespace SmartHopper.Providers.CustomApiSample
{
    /// <summary>Settings surface for the custom non-OpenAI sample provider.</summary>
    public sealed class CustomApiSampleProviderSettings : AIProviderSettings
    {
        public CustomApiSampleProviderSettings(IAIProvider provider)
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
                    Description = "API key sent through the x-api-key authentication scheme by the SDK pipeline.",
                },
                new SettingDescriptor
                {
                    Name = "BaseUrl",
                    Type = typeof(string),
                    DefaultValue = CustomApiSampleProvider.DefaultBaseUrl,
                    DisplayName = "Base URL",
                    Section = "Connection",
                    Description = "Root URL of the custom generation API used by this sample.",
                },
                new SettingDescriptor
                {
                    Name = "Model",
                    Type = typeof(string),
                    DefaultValue = "custom-chat-small",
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
                    Description = "Use newline-delimited JSON streaming for incremental chat responses.",
                },
                new SettingDescriptor
                {
                    Name = "MaxTokens",
                    Type = typeof(int),
                    DefaultValue = 1024,
                    DisplayName = "Max Tokens",
                    Section = "Model Settings",
                    Description = "Maximum output tokens. Must be greater than zero because this API requires the field.",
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

            return this.ValidateMaxTokens(settings, reportError: true, allowZero: false)
                && this.ValidateTemperature(settings, reportError: true);
        }
    }
}
