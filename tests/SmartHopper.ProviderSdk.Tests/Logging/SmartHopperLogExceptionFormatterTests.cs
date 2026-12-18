/*
 * SmartHopper Provider SDK
 * Copyright (c) 2024-2026 Marc Roca Musach + SmartHopper Community
 *
 * Licensed under the MIT License. See LICENSE in the repository root
 * for license information.
 */

namespace SmartHopper.ProviderSdk.Tests.Logging
{
    using System;
    using SmartHopper.ProviderSdk.Logging;
    using Xunit;

    /// <summary>
    /// Tests for <see cref="SmartHopperLogExceptionFormatter"/>.
    /// </summary>
    public sealed class SmartHopperLogExceptionFormatterTests
    {
        [Fact]
        public void FormatException_IncludesTypeAndMessage()
        {
            var ex = new InvalidOperationException("Something went wrong");
            var result = SmartHopperLogExceptionFormatter.FormatException(ex, "context");

            Assert.Contains("InvalidOperationException", result);
            Assert.Contains("Something went wrong", result);
            Assert.Contains("context:", result);
        }

        [Fact]
        public void FormatException_IncludesInnerException()
        {
            var inner = new ArgumentException("Bad arg");
            var ex = new InvalidOperationException("Outer", inner);
            var result = SmartHopperLogExceptionFormatter.FormatException(ex);

            Assert.Contains("InvalidOperationException: Outer", result);
            Assert.Contains("ArgumentException: Bad arg", result);
            Assert.Contains("Inner exception:", result);
        }

        [Fact]
        public void FormatException_IncludesDataEntries()
        {
            var ex = new InvalidOperationException("Failure");
            ex.Data["key"] = "value";
            var result = SmartHopperLogExceptionFormatter.FormatException(ex);

            Assert.Contains("Data:", result);
            Assert.Contains("key=value", result);
        }

        [Fact]
        public void FormatException_NullInput_ReturnsDefaultMessage()
        {
            var result = SmartHopperLogExceptionFormatter.FormatException(null, "init");
            Assert.Contains("init: No exception provided", result);
        }

        [Fact]
        public void FormatException_NullInputWithoutContext_ReturnsDefaultMessage()
        {
            var result = SmartHopperLogExceptionFormatter.FormatException(null);
            Assert.Equal("No exception provided", result);
        }
    }
}
