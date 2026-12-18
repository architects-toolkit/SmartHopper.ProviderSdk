/*
 * SmartHopper Provider SDK
 * Copyright (c) 2024-2026 Marc Roca Musach + SmartHopper Community
 *
 * Licensed under the MIT License. See LICENSE in the repository root
 * for license information.
 */

namespace SmartHopper.ProviderSdk.Utilities
{
    /// <summary>
    /// Helper class for JSON path operations and error message formatting.
    /// Provides centralized utilities for working with JSON paths in both Components and Infrastructure layers.
    /// </summary>
    public static class JsonPathHelper
    {
        /// <summary>
        /// Formats an error message with JSON path information.
        /// </summary>
        /// <param name="jsonPath">The JSON path where the error occurred (e.g., "results[29].Effect").</param>
        /// <param name="errorMessage">The error message details.</param>
        /// <returns>Formatted error message string.</returns>
        public static string FormatJsonPathError(string jsonPath, string errorMessage)
        {
            if (string.IsNullOrWhiteSpace(jsonPath))
            {
                return $"Error: {errorMessage}";
            }

            return $"JSON Path: '{jsonPath}' | Error: {errorMessage}";
        }

        /// <summary>
        /// Formats a warning message with JSON path information.
        /// </summary>
        /// <param name="jsonPath">The JSON path where the warning occurred.</param>
        /// <param name="warningMessage">The warning message details.</param>
        /// <returns>Formatted warning message string.</returns>
        public static string FormatJsonPathWarning(string jsonPath, string warningMessage)
        {
            if (string.IsNullOrWhiteSpace(jsonPath))
            {
                return warningMessage;
            }

            return $"JSON Path: '{jsonPath}' | {warningMessage}";
        }

        /// <summary>
        /// Formats a validation error with JSON path information.
        /// </summary>
        /// <param name="jsonPath">The JSON path where the validation error occurred.</param>
        /// <param name="validationMessage">The validation error message.</param>
        /// <returns>Formatted validation error message string.</returns>
        public static string FormatJsonPathValidationError(string jsonPath, string validationMessage)
        {
            if (string.IsNullOrWhiteSpace(jsonPath))
            {
                return $"Validation Error: {validationMessage}";
            }

            return $"JSON Path: '{jsonPath}' | Validation Error: {validationMessage}";
        }

        /// <summary>
        /// Formats a field mapping error with the source path information.
        /// </summary>
        /// <param name="sourcePath">The source path being mapped (e.g., "Request.PropertyName").</param>
        /// <param name="targetKey">The target JSON key being mapped to.</param>
        /// <param name="errorMessage">The mapping error message.</param>
        /// <returns>Formatted mapping error message string.</returns>
        public static string FormatJsonPathMappingError(string sourcePath, string targetKey, string errorMessage)
        {
            if (string.IsNullOrWhiteSpace(sourcePath))
            {
                return $"Mapping to '{targetKey}': {errorMessage}";
            }

            return $"JSON Path: '{targetKey}' (from '{sourcePath}') | Error: {errorMessage}";
        }
    }
}
