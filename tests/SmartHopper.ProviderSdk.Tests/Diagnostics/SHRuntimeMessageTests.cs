/*
 * SmartHopper Provider SDK
 * Copyright (c) 2024-2026 Marc Roca Musach + SmartHopper Community
 *
 * Licensed under the MIT License. See LICENSE in the repository root
 * for license information.
 */

namespace SmartHopper.ProviderSdk.Tests.Diagnostics
{
    using SmartHopper.ProviderSdk.Diagnostics;
    using Xunit;

    /// <summary>
    /// Tests for <see cref="SHRuntimeMessage"/>.
    /// </summary>
    [Collection("ProviderSdk")]
    public class SHRuntimeMessageTests
    {
#if NET7_WINDOWS
        private const string PlatformSuffix = " [Windows]";
#else
        private const string PlatformSuffix = " [Core]";
#endif

        [Fact(DisplayName = nameof(Constructor_StoresAllProperties) + PlatformSuffix)]
        public void Constructor_StoresAllProperties()
        {
            var message = new SHRuntimeMessage(
                SHRuntimeMessageSeverity.Warning,
                SHRuntimeMessageOrigin.Tool,
                SHMessageCode.ToolExecutionError,
                "message text",
                false);

            Assert.Equal(SHRuntimeMessageSeverity.Warning, message.Severity);
            Assert.Equal(SHRuntimeMessageOrigin.Tool, message.Origin);
            Assert.Equal(SHMessageCode.ToolExecutionError, message.Code);
            Assert.Equal("message text", message.Message);
            Assert.False(message.Surfaceable);
        }

        [Fact(DisplayName = nameof(Constructor_NullMessageBecomesEmpty) + PlatformSuffix)]
        public void Constructor_NullMessageBecomesEmpty()
        {
            var message = new SHRuntimeMessage(
                SHRuntimeMessageSeverity.Info,
                SHRuntimeMessageOrigin.Return,
                SHMessageCode.Unknown,
                null!);

            Assert.Equal(string.Empty, message.Message);
        }

        [Fact(DisplayName = nameof(Constructor_SurfaceableDefaultsToTrue) + PlatformSuffix)]
        public void Constructor_SurfaceableDefaultsToTrue()
        {
            var message = new SHRuntimeMessage(
                SHRuntimeMessageSeverity.Info,
                SHRuntimeMessageOrigin.Return,
                SHMessageCode.Unknown,
                "message text");

            Assert.True(message.Surfaceable);
        }

        [Fact(DisplayName = nameof(Constructor_SurfaceableCanBeFalse) + PlatformSuffix)]
        public void Constructor_SurfaceableCanBeFalse()
        {
            var message = new SHRuntimeMessage(
                SHRuntimeMessageSeverity.Debug,
                SHRuntimeMessageOrigin.Return,
                SHMessageCode.Unknown,
                "message text",
                false);

            Assert.False(message.Surfaceable);
        }
    }
}
