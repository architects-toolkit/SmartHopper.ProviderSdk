/*
 * SmartHopper Provider SDK
 * Copyright (c) 2024-2026 Marc Roca Musach + SmartHopper Community
 *
 * Licensed under the MIT License. See LICENSE in the repository root
 * for license information.
 */

using SmartHopper.ProviderSdk.Diagnostics;
namespace SmartHopper.ProviderSdk.Hosting
{
    /// <summary>
    /// Surface that providers use to emit user-visible runtime messages and metrics
    /// without depending on host-side runtime-message UI.
    /// </summary>
    public interface IProviderDiagnostics
    {
        /// <summary>
        /// Surface a runtime message to the user. The host decides where to render it
        /// (component balloon, WebChat banner, status bar, etc.).
        /// </summary>
        void Report(string providerName, SHRuntimeMessage message);
    }

    /// <summary>
    /// No-op diagnostics sink used when SDK code runs without a host attached.
    /// </summary>
    public sealed class NullProviderDiagnostics : IProviderDiagnostics
    {
        /// <inheritdoc />
        public void Report(string providerName, SHRuntimeMessage message)
        {
        }
    }
}
