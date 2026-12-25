using System;
using CryptoExchange.Net.Logging.Extensions;
using Microsoft.Extensions.Logging;
using Moq;
using NUnit.Framework;

namespace CryptoExchange.Net.UnitTests;

[TestFixture]
public class RateLimitLoggingTests
{
    [Test]
    public void AppliedConnectionUsesAdmissionEventName()
    {
        var logger = new Mock<ILogger>();
        logger.Setup(x => x.IsEnabled(LogLevel.Trace)).Returns(true);

        logger.Object.RateLimitAppliedConnection(1, "connections", "10 per second", 2);

        logger.Verify(x => x.Log(
            LogLevel.Trace,
            It.Is<EventId>(id => id.Id == 6004 && id.Name == "RateLimitAppliedConnection"),
            It.IsAny<It.IsAnyType>(),
            It.IsAny<Exception?>(),
            It.IsAny<Func<It.IsAnyType, Exception?, string>>()), Times.Once);
    }
}
