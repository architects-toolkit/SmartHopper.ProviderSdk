/*
 * SmartHopper Provider SDK
 * Copyright (c) 2024-2026 Marc Roca Musach + SmartHopper Community
 *
 * Licensed under the MIT License. See LICENSE in the repository root
 * for license information.
 */

using System;
using System.Collections.Generic;
using System.Linq;
namespace SmartHopper.ProviderSdk.AICall.Metrics
{
    /// <summary>
    /// Ordered list of per-call metrics for a single component solve.
    /// Single-entry lists represent the common case (one provider/model).
    /// Multi-entry lists arise when modality fallback, img2text, or any other
    /// sub-call uses a different provider or model from the main call.
    /// </summary>
    public sealed class AIMetricsList
    {
        private readonly List<AIMetrics> _entries = new();

        /// <summary>Gets the ordered metrics entries.</summary>
        public IReadOnlyList<AIMetrics> Entries => this._entries;

        /// <summary>True when all entries share the same Provider and Model.</summary>
        public bool IsSingleProvider =>
            this._entries.Count <= 1 ||
            this._entries.All(m =>
                string.Equals(m.Provider, this._entries[0].Provider, StringComparison.OrdinalIgnoreCase)
                && string.Equals(m.Model, this._entries[0].Model, StringComparison.OrdinalIgnoreCase));

        /// <summary>
        /// Adds an entry. Each call appends a distinct entry so that multi-branch
        /// solves emit one metric per branch. Entries are never merged.
        /// </summary>
        public void Add(AIMetrics metrics, string role = null)
        {
            if (metrics == null) return;
            var entry = string.IsNullOrEmpty(role) ? metrics : metrics with { Role = role };
            this._entries.Add(entry);
        }

    }
}
