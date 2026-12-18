/*
 * SmartHopper Provider SDK
 * Copyright (c) 2024-2026 Marc Roca Musach + SmartHopper Community
 *
 * Licensed under the MIT License. See LICENSE in the repository root
 * for license information.
 */

using System;
using SmartHopper.ProviderSdk.AICall.Core.Base;

namespace SmartHopper.ProviderSdk.AICall.Core.Interactions
{
    /// <summary>
    /// Conversation-level record of the document the chat is working on: which document is active
    /// when the chat starts, when the active document switches, and a deterministic summary of canvas
    /// changes since the last AI response. Persisted in history, rendered as a compact card in chat UIs,
    /// and sent to the model as user-side text through <see cref="IAIModelProjectedInteraction"/>.
    /// </summary>
    public sealed record AIInteractionDocumentEvent : AIInteractionBase, IAIKeyedInteraction, IAIRenderInteraction, IAIModelProjectedInteraction
    {
        /// <summary>
        /// Gets the unique identifier of this event. Keeps repeated identical events (e.g. switching back and
        /// forth between two documents) distinct in UI keying and history.
        /// </summary>
        public Guid Id { get; init; } = Guid.NewGuid();

        /// <summary>
        /// Gets the kind of document event.
        /// </summary>
        public AIDocumentEventKind Kind { get; init; }

        /// <summary>
        /// Gets the identifier of the document the event refers to, or null when no document is active.
        /// </summary>
        public string? DocumentId { get; init; }

        /// <summary>
        /// Gets the display name of the document the event refers to, or null when no document is active.
        /// </summary>
        public string? DocumentName { get; init; }

        /// <summary>
        /// Gets the deterministic Markdown text describing the event. The same text is shown in the UI and sent to the model.
        /// </summary>
        public string Content { get; init; }

        /// <summary>
        /// Gets the agent. Document events are user-side observations, so they are always <see cref="AIAgent.User"/>.
        /// The init accessor is intentionally a no-op.
        /// </summary>
        public override AIAgent Agent
        {
            get => AIAgent.User;
            init { /* Fixed agent; init retained for base-class/serialization compatibility. */ }
        }

        /// <inheritdoc />
        public override string ToString()
        {
            return this.Content ?? string.Empty;
        }

        /// <inheritdoc />
        public string GetModelContent()
        {
            return string.IsNullOrWhiteSpace(this.Content) ? string.Empty : $"[Canvas] {this.Content}";
        }

        /// <inheritdoc />
        public string GetStreamKey()
        {
            return $"document-event:{this.Id:N}";
        }

        /// <inheritdoc />
        public string GetDedupKey()
        {
            return this.GetStreamKey();
        }

        /// <summary>
        /// Gets the CSS role class used when rendering. Reuses the collapsible system card style.
        /// </summary>
        /// <returns>The role class.</returns>
        public string GetRoleClassForRender()
        {
            return "system";
        }

        /// <summary>
        /// Gets the header label used when rendering.
        /// </summary>
        /// <returns>The display name.</returns>
        public string GetDisplayNameForRender()
        {
            return "Canvas";
        }

        /// <inheritdoc />
        public string GetRawContentForRender()
        {
            return this.Content ?? string.Empty;
        }

        /// <summary>
        /// Document events do not include a reasoning section.
        /// </summary>
        /// <returns>An empty string.</returns>
        public string GetRawReasoningForRender()
        {
            return string.Empty;
        }
    }
}
