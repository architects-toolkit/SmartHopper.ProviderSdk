/*
 * SmartHopper Provider SDK
 * Copyright (c) 2024-2026 Marc Roca Musach + SmartHopper Community
 *
 * Licensed under the MIT License. See LICENSE in the repository root
 * for license information.
 */

namespace SmartHopper.ProviderSdk.Tests.AICall.Core.Interactions
{
    using Newtonsoft.Json.Linq;
    using SmartHopper.ProviderSdk.AICall.Core.Base;
    using SmartHopper.ProviderSdk.AICall.Core.Interactions;
    using Xunit;

    /// <summary>
    /// Tests for <see cref="OpenAICompatibleImageCodec"/> response-side helpers.
    /// </summary>
    [Collection("ProviderSdk")]
    public class OpenAICompatibleImageCodecTests
    {
        /// <summary>A data-URI image entry decodes into ImageData + MimeType.</summary>
        [Fact]
        public void ExtractImages_DataUri_ReturnsBase64Image()
        {
            var message = JObject.Parse(@"{
                ""role"": ""assistant"",
                ""images"": [{
                    ""type"": ""image_url"",
                    ""image_url"": { ""url"": ""data:image/png;base64,iVBORw0KGgoAAAANS"" }
                }]
            }");

            var images = OpenAICompatibleImageCodec.ExtractImages(message);

            var image = Assert.Single(images);
            Assert.Equal("iVBORw0KGgoAAAANS", image.ImageData);
            Assert.Equal("image/png", image.MimeType);
            Assert.Equal(AIAgent.Assistant, image.Agent);
            Assert.Null(image.ImageUrl);
        }

        /// <summary>A remote URL entry decodes into ImageUrl.</summary>
        [Fact]
        public void ExtractImages_RemoteUrl_ReturnsLinkedImage()
        {
            var message = JObject.Parse(@"{
                ""role"": ""assistant"",
                ""images"": [{
                    ""type"": ""image_url"",
                    ""image_url"": { ""url"": ""https://files.example.com/img/abc.png"" }
                }]
            }");

            var images = OpenAICompatibleImageCodec.ExtractImages(message);

            var image = Assert.Single(images);
            Assert.Equal("https://files.example.com/img/abc.png", image.ImageUrl?.ToString());
            Assert.Equal(AIAgent.Assistant, image.Agent);
            Assert.Null(image.ImageData);
        }

        /// <summary>A message without an images array yields no interactions.</summary>
        [Fact]
        public void ExtractImages_NoImages_ReturnsEmpty()
        {
            var message = JObject.Parse(@"{ ""role"": ""assistant"", ""content"": ""hello"" }");

            Assert.Empty(OpenAICompatibleImageCodec.ExtractImages(message));
        }

        /// <summary>Malformed entries are skipped without failing the rest.</summary>
        [Fact]
        public void ExtractImages_SkipsUndecodableEntries()
        {
            var message = JObject.Parse(@"{
                ""images"": [
                    { ""type"": ""image_url"" },
                    { ""type"": ""image_url"", ""image_url"": { ""url"": ""data:image/jpeg;base64,QUJD"" } },
                    { ""type"": ""image_url"", ""image_url"": { ""url"": ""not a uri"" } }
                ]
            }");

            var images = OpenAICompatibleImageCodec.ExtractImages(message);

            var image = Assert.Single(images);
            Assert.Equal("QUJD", image.ImageData);
            Assert.Equal("image/jpeg", image.MimeType);
        }
    }
}
