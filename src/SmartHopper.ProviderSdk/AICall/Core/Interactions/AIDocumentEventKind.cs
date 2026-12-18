/*
 * SmartHopper Provider SDK
 * Copyright (c) 2024-2026 Marc Roca Musach + SmartHopper Community
 *
 * Licensed under the MIT License. See LICENSE in the repository root
 * for license information.
 */

namespace SmartHopper.ProviderSdk.AICall.Core.Interactions
{
    /// <summary>
    /// Kind of an <see cref="AIInteractionDocumentEvent"/>.
    /// </summary>
    public enum AIDocumentEventKind
    {
        /// <summary>The document that is active when the conversation starts.</summary>
        ActiveDocument,

        /// <summary>The active document changed between AI responses.</summary>
        SwitchedDocument,

        /// <summary>The active document's canvas changed since the last AI response.</summary>
        CanvasChanged,
    }
}
