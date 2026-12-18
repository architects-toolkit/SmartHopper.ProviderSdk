/*
 * SmartHopper Provider SDK
 * Copyright (c) 2024-2026 Marc Roca Musach + SmartHopper Community
 *
 * Licensed under the MIT License. See LICENSE in the repository root
 * for license information.
 */

using System;
using Newtonsoft.Json.Linq;

namespace SmartHopper.ProviderSdk.AICall.JsonSchemas
{
    /// <summary>
    /// Shared JSON schema adapter for OpenAI-compatible providers.
    /// Wraps non-object root schemas into an object root so providers that require
    /// object-root schemas for structured outputs can consume them.
    /// </summary>
    public class OpenAICompatibleJsonSchemaAdapter : IJsonSchemaAdapter
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="OpenAICompatibleJsonSchemaAdapter"/> class.
        /// </summary>
        /// <param name="providerName">The provider name this adapter applies to.</param>
        public OpenAICompatibleJsonSchemaAdapter(string providerName)
        {
            this.ProviderName = providerName ?? throw new ArgumentNullException(nameof(providerName));
        }

        /// <inheritdoc/>
        public string ProviderName { get; }

        /// <inheritdoc/>
        public virtual (JObject wrapped, SchemaWrapperInfo info) Wrap(JObject schema)
        {
            if (schema is null)
            {
                throw new ArgumentNullException(nameof(schema));
            }

            var schemaType = schema["type"]?.ToString();

            // Object-root schemas are sent as-is
            if (string.Equals(schemaType, "object", StringComparison.OrdinalIgnoreCase))
            {
                return (schema, new SchemaWrapperInfo
                {
                    IsWrapped = false,
                    ProviderName = this.ProviderName,
                });
            }

            // Arrays are wrapped under an "items" property
            if (string.Equals(schemaType, "array", StringComparison.OrdinalIgnoreCase))
            {
                var wrapped = new JObject
                {
                    ["type"] = "object",
                    ["properties"] = new JObject { ["items"] = schema },
                    ["required"] = new JArray { "items" },
                    ["additionalProperties"] = false,
                };

                return (wrapped, new SchemaWrapperInfo
                {
                    IsWrapped = true,
                    WrapperType = "array",
                    PropertyName = "items",
                    ProviderName = this.ProviderName,
                });
            }

            // Primitive types are wrapped under a "value" property
            if (schemaType == "string" || schemaType == "number" || schemaType == "integer" || schemaType == "boolean")
            {
                var wrapped = new JObject
                {
                    ["type"] = "object",
                    ["properties"] = new JObject { ["value"] = schema },
                    ["required"] = new JArray { "value" },
                    ["additionalProperties"] = false,
                };

                return (wrapped, new SchemaWrapperInfo
                {
                    IsWrapped = true,
                    WrapperType = schemaType,
                    PropertyName = "value",
                    ProviderName = this.ProviderName,
                });
            }

            // Unknown or missing type: wrap under a generic "data" property
            var generic = new JObject
            {
                ["type"] = "object",
                ["properties"] = new JObject { ["data"] = schema },
                ["required"] = new JArray { "data" },
                ["additionalProperties"] = false,
            };

            return (generic, new SchemaWrapperInfo
            {
                IsWrapped = true,
                WrapperType = "unknown",
                PropertyName = "data",
                ProviderName = this.ProviderName,
            });
        }

        /// <inheritdoc/>
        public virtual string Unwrap(string content, SchemaWrapperInfo info)
        {
            // Default service logic is sufficient for most OpenAI-compatible providers.
            return content;
        }
    }
}
