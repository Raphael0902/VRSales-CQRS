
using System;
using System.Linq;
using System.Text.Json.Nodes;
using FluentAssertions;
using StorIA.Storia.Analytics.Processor.Models;
using Storia.Analytics.Processor.Services.Transformations;
using Xunit;

namespace StorIA.Storia.Analytics.Processor.Tests.Strategies.Losses;

public class LossReportedTransformationStrategyTests
{
    private readonly LossReportedTransformationStrategy _strategy;

    public LossReportedTransformationStrategyTests()
    {
        _strategy = new LossReportedTransformationStrategy();
    }

    [Fact]
    public void EventType_Should_ReturnCorrectValue()
    {
        // Assert
        _strategy.EventType.Should().Be("LossReported_v1");
    }

    [Fact]
    public void Transform_Should_ReturnCorrectFactLoss()
    {
        // Arrange
        var now = DateTime.UtcNow;
        var payload = new JsonObject
        {
            ["AggregateId"] = Guid.NewGuid(),
            ["TenantId"] = Guid.NewGuid(),
            ["Description"] = "Test Loss",
            ["Amount"] = 100.0m,
            ["DateOfLoss"] = now,
            ["ReportedBy"] = Guid.NewGuid(),
            ["OccurredOn"] = now
        };

        // Act
        var result = _strategy.Transform(payload).FirstOrDefault();

        // Assert
        result.Should().NotBeNull();
        result.Should().BeOfType<FactLoss>();
        var factLoss = (FactLoss)result;
        factLoss.LossId.Should().Be(payload["AggregateId"].GetValue<Guid>());
        factLoss.TenantId.Should().Be(payload["TenantId"].GetValue<Guid>());
        factLoss.Description.Should().Be(payload["Description"].GetValue<string>());
        factLoss.Amount.Should().Be(payload["Amount"].GetValue<decimal>());
        factLoss.DateOfLoss.Should().BeCloseTo(now, TimeSpan.FromSeconds(1));
        factLoss.ReportedBy.Should().Be(payload["ReportedBy"].GetValue<Guid>());
        factLoss.OccurredOn.Should().BeCloseTo(now, TimeSpan.FromSeconds(1));
    }
}
