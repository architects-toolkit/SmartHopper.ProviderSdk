/*
 * SmartHopper Provider SDK
 * Copyright (c) 2024-2026 Marc Roca Musach + SmartHopper Community
 *
 * Licensed under the MIT License. See LICENSE in the repository root
 * for license information.
 */

using System;
using Newtonsoft.Json.Linq;
using SmartHopper.ProviderSdk.AICall.Core.Base;
using SmartHopper.ProviderSdk.AICall.Metrics;
namespace SmartHopper.ProviderSdk.AICall.Core.Interactions
{
    /// <summary>
    /// Base record for all interactions, centralizing common properties and defaults.
    /// Provides a unified TurnId used to identify a logical turn across streaming and finalization.
    /// </summary>
    public abstract record AIInteractionBase : IAIInteraction
    {
        /// <inheritdoc />
        public virtual string TurnId { get; init; }

        /// <inheritdoc />
        public virtual DateTime Time { get; init; } = DateTime.UtcNow;

        /// <inheritdoc />
        public virtual AIAgent Agent { get; init; }

        /// <inheritdoc />
        public virtual AIMetrics Metrics { get; init; } = new AIMetrics();

        /// <inheritdoc />
        public virtual SourceContentReference SourceReference { get; init; }

        /// <inheritdoc />
        public virtual JObject ProviderData { get; init; }

        /// <inheritdoc />
        public virtual IAIInteraction WithSourceReference(SourceContentReference source)
            => this with { SourceReference = source };

        /// <inheritdoc />
        public virtual IAIInteraction WithTurnId(string turnId)
            => this with { TurnId = turnId };

        /// <inheritdoc />
        public virtual IAIInteraction WithTime(DateTime time)
            => this with { Time = time };

        /// <inheritdoc />
        public virtual IAIInteraction WithAgent(AIAgent agent)
            => this with { Agent = agent };

        /// <inheritdoc />
        public virtual IAIInteraction WithMetrics(AIMetrics metrics)
            => this with { Metrics = metrics };
    }
}
