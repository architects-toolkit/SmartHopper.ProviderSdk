/*
 * SmartHopper Provider SDK
 * Copyright (c) 2024-2026 Marc Roca Musach + SmartHopper Community
 *
 * Licensed under the MIT License. See LICENSE in the repository root
 * for license information.
 */

namespace SmartHopper.ProviderSdk.Tests.AIProviders
{
    using System;
    using System.Collections.Generic;
    using System.Drawing;
    using Newtonsoft.Json.Linq;
    using SmartHopper.ProviderSdk.AICall.Core.Interactions;
    using SmartHopper.ProviderSdk.AICall.Core.Requests;
    using SmartHopper.ProviderSdk.AIModels;
    using SmartHopper.ProviderSdk.AIProviders;
    using SmartHopper.ProviderSdk.Settings;
    using SmartHopper.ProviderSdk.Tests.TestHelpers;
    using Xunit;

    /// <summary>
    /// Tests for <see cref="AIProvider.GetDefaultModel"/> model resolution,
    /// including providers whose Model descriptor default re-enters the method lazily.
    /// </summary>
    [Collection("ProviderSdk")]
    public sealed class AIProviderGetDefaultModelTests
    {
#if NET7_WINDOWS
        private const string PlatformSuffix = " [Windows]";
#else
        private const string PlatformSuffix = " [Core]";
#endif

        [Fact(DisplayName = nameof(GetDefaultModel_DoesNotEvaluateDescriptorLazyDefault) + PlatformSuffix)]
        public void GetDefaultModel_DoesNotEvaluateDescriptorLazyDefault()
        {
            ProviderSdkTestHelper.ResetCapabilityRegistry();
            RegisterModel("registry-default", isDefault: true);

            var provider = new ReentrantModelProvider();
            provider.RefreshCachedSettings(new Dictionary<string, object>());

            var model = provider.GetDefaultModel();

            Assert.Equal("registry-default", model);
            Assert.Equal(0, provider.LazyDefaultEvaluations);
        }

        [Fact(DisplayName = nameof(GetDefaultModel_PrefersConfiguredModel) + PlatformSuffix)]
        public void GetDefaultModel_PrefersConfiguredModel()
        {
            ProviderSdkTestHelper.ResetCapabilityRegistry();
            RegisterModel("configured-model");
            RegisterModel("registry-default", isDefault: true);

            var provider = new ReentrantModelProvider();
            provider.RefreshCachedSettings(new Dictionary<string, object> { ["Model"] = "configured-model" });

            var model = provider.GetDefaultModel();

            Assert.Equal("configured-model", model);
            Assert.Equal(0, provider.LazyDefaultEvaluations);
        }

        [Fact(DisplayName = nameof(GetModelSetting_LazyDefaultResolvesRegistryDefault) + PlatformSuffix)]
        public void GetModelSetting_LazyDefaultResolvesRegistryDefault()
        {
            ProviderSdkTestHelper.ResetCapabilityRegistry();
            RegisterModel("registry-default", isDefault: true);

            var provider = new ReentrantModelProvider();
            provider.RefreshCachedSettings(new Dictionary<string, object>());

            var model = provider.GetModelSetting();

            Assert.Equal("registry-default", model);
            Assert.Equal(1, provider.LazyDefaultEvaluations);
        }

        private static void RegisterModel(string model, bool isDefault = false)
        {
            AIModelCapabilityRegistry.Instance.SetCapabilities(new AIModelCapabilities
            {
                Provider = ReentrantModelProvider.ProviderName.ToLowerInvariant(),
                Model = model,
                Capabilities = AICapability.Text2Text,
                Default = isDefault ? AICapability.Text2Text : AICapability.None,
            });
        }

        /// <summary>
        /// Provider whose Model descriptor lazily re-enters <see cref="AIProvider.GetDefaultModel"/>,
        /// matching the unconfigured-provider descriptor pattern (e.g. Ollama, LocalAI).
        /// </summary>
        private sealed class ReentrantModelProvider : AIProvider
        {
            public const string ProviderName = "ReentrantProvider";

            public int LazyDefaultEvaluations;

            public override string Name => ProviderName;

            public override Image Icon => new Bitmap(1, 1);

            public override bool IsEnabled => true;

            public override bool IsConfigured => true;

            public override Uri DefaultServerUrl => new Uri("https://fake.example/");

            public override IEnumerable<SettingDescriptor> GetSettingDescriptors()
            {
                var descriptor = new SettingDescriptor { Name = "Model", Type = typeof(string) };
                descriptor.SetLazyDefault(() =>
                {
                    this.LazyDefaultEvaluations++;
                    return this.GetDefaultModel() ?? string.Empty;
                });
                return new[] { descriptor };
            }

            public string? GetModelSetting()
            {
                return this.GetSetting<string>("Model");
            }

            public override string Encode(AIRequestCall request)
            {
                return "{}";
            }

            public override string Encode(IAIInteraction interaction)
            {
                return "{}";
            }

            public override List<IAIInteraction> Decode(JObject response)
            {
                return new List<IAIInteraction>();
            }
        }
    }
}
