/*
 * SmartHopper Provider SDK
 * Copyright (c) 2024-2026 Marc Roca Musach + SmartHopper Community
 *
 * Licensed under the MIT License. See LICENSE in the repository root
 * for license information.
 */

namespace SmartHopper.ProviderSdk.Settings
{
    /// <summary>
    /// Associates a setting value with the text shown for it in a selection control.
    /// </summary>
    public sealed class SettingOption
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="SettingOption"/> class.
        /// </summary>
        /// <param name="value">The value persisted by the setting.</param>
        /// <param name="label">The value displayed to the user.</param>
        public SettingOption(object value, string label)
        {
            this.Value = value;
            this.Label = label;
        }

        /// <summary>
        /// Gets the value persisted by the setting.
        /// </summary>
        public object Value { get; }

        /// <summary>
        /// Gets the value displayed to the user.
        /// </summary>
        public string Label { get; }

        /// <inheritdoc/>
        public override string ToString() => this.Label;
    }
}
