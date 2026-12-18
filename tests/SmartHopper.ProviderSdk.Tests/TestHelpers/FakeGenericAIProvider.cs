/*
 * SmartHopper Provider SDK
 * Copyright (c) 2024-2026 Marc Roca Musach + SmartHopper Community
 *
 * Licensed under the MIT License. See LICENSE in the repository root
 * for license information.
 */

namespace SmartHopper.ProviderSdk.Tests.TestHelpers
{
    using System;
    using System.Collections.Generic;
    using System.Drawing;
    using System.Linq;
    using Newtonsoft.Json.Linq;
    using SmartHopper.ProviderSdk.AICall.Core.Interactions;
    using SmartHopper.ProviderSdk.AICall.Core.Requests;
    using SmartHopper.ProviderSdk.AICall.Core.Returns;
    using SmartHopper.ProviderSdk.AIProviders;
    using SmartHopper.ProviderSdk.Logging;

    /// <summary>
    /// Generic AI provider used by SDK typed-logger tests.
    /// </summary>
    public sealed class FakeGenericAIProvider : AIProvider<FakeGenericAIProvider>
    {
        /// <summary>
        /// The canonical provider name used in tests.
        /// </summary>
        public const string ProviderName = "FakeGenericProvider";

        private FakeGenericAIProvider()
        {
        }

        /// <inheritdoc />
        public override string Name => ProviderName;

        /// <inheritdoc />
        public override Image Icon => new Bitmap(1, 1);

        /// <inheritdoc />
        public override bool IsEnabled => true;

        /// <inheritdoc />
        public override bool IsConfigured => true;

        /// <inheritdoc />
        public override Uri DefaultServerUrl => new Uri("https://fake.example/");

        /// <inheritdoc />
        public override string Encode(AIRequestCall request)
        {
            return "{}";
        }

        /// <inheritdoc />
        public override string Encode(IAIInteraction interaction)
        {
            return "{}";
        }

        /// <inheritdoc />
        public override List<IAIInteraction> Decode(JObject response)
        {
            return new List<IAIInteraction>();
        }

        /// <summary>
        /// Gets the typed logger for test assertions.
        /// </summary>
        public ILogger<FakeGenericAIProvider> ExposedLog => this.Log;
    }
}
