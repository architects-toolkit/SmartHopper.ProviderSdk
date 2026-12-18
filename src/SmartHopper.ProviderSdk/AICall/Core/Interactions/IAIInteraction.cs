/*
 * SmartHopper Provider SDK
 * Copyright (c) 2024-2026 Marc Roca Musach + SmartHopper Community
 *
 * Licensed under the MIT License. See LICENSE in the repository root
 * for license information.
 */

/*
 * Portions of this code adapted from:
 * https://github.com/agreentejada/winforms-chat
 * MIT License
 * Copyright (c) 2020 agreentejada
 */

using System;
using Newtonsoft.Json.Linq;
using SmartHopper.ProviderSdk.AICall.Core.Base;
using SmartHopper.ProviderSdk.AICall.Metrics;
namespace SmartHopper.ProviderSdk.AICall.Core.Interactions
{
    public interface IAIInteraction
    {
        /// <summary>
        /// Gets the per-turn stable identifier for this interaction.
        /// All interactions that belong to the same logical assistant turn must share the same TurnId.
        /// UI renderers may use this as a unified key for both streaming aggregation and persisted history.
        /// </summary>
        string TurnId { get; init; }

        /// <summary>
        /// Gets the timestamp of the interaction.
        /// </summary>
        DateTime Time { get; init; }

        /// <summary>
        /// Gets the agent of the interaction.
        /// </summary>
        AIAgent Agent { get; init; }

        /// <summary>
        /// Gets the metrics associated with the interaction.
        /// </summary>
        AIMetrics Metrics { get; init; }

        /// <summary>
        /// Gets the provenance of this interaction inside a source document, when known.
        /// Lets text, images and tool outputs carry their page/figure attribution end-to-end.
        /// </summary>
        SourceContentReference SourceReference { get; init; }

        /// <summary>
        /// Gets opaque provider-owned data captured verbatim from a response and echoed
        /// back on subsequent requests (e.g. Gemini's <c>thoughtSignature</c> on
        /// function-call parts, required for multi-turn tool calling). Consumers must
        /// never interpret the contents; each provider codec owns its keys and decides
        /// where to re-emit them.
        /// </summary>
        JObject ProviderData { get; init; }

        /// <summary>
        /// Returns a new <see cref="IAIInteraction"/> of the same concrete type with the specified
        /// <see cref="TurnId"/>, preserving all other fields.
        /// </summary>
        IAIInteraction WithTurnId(string turnId);

        /// <summary>
        /// Returns a new <see cref="IAIInteraction"/> of the same concrete type with the specified
        /// <see cref="Time"/>, preserving all other fields.
        /// </summary>
        IAIInteraction WithTime(DateTime time);

        /// <summary>
        /// Returns a new <see cref="IAIInteraction"/> of the same concrete type with the specified
        /// <see cref="Agent"/>, preserving all other fields.
        /// </summary>
        IAIInteraction WithAgent(AIAgent agent);

        /// <summary>
        /// Returns a new <see cref="IAIInteraction"/> of the same concrete type with the specified
        /// <see cref="Metrics"/>, preserving all other fields.
        /// </summary>
        IAIInteraction WithMetrics(AIMetrics metrics);

        /// <summary>
        /// Returns a new <see cref="IAIInteraction"/> of the same concrete type with the specified
        /// <see cref="SourceReference"/>, preserving all other fields.
        /// </summary>
        IAIInteraction WithSourceReference(SourceContentReference source);
    }
}
