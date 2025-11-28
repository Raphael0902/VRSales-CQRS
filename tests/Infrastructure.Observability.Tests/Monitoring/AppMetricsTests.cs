using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using FluentAssertions;
using Prometheus;
using StorIA.Infrastructure.Monitoring;
using Xunit;

namespace StorIA.Infrastructure.Observability.Tests.Monitoring
{
    public class AppMetricsTests
    {
        private readonly AppMetrics _sut;

        public AppMetricsTests()
        {
            _sut = new AppMetrics();
            // NOTE: prometheus-net's static registry cannot be easily cleared without re-architecting the SUT.
            // Therefore, tests will measure the delta before and after an action to ensure correctness.
        }

        private async Task<string> CollectMetricsAsync()
        {
            using var stream = new MemoryStream();
            await Metrics.DefaultRegistry.CollectAndExportAsTextAsync(stream);
            stream.Position = 0;
            using var reader = new StreamReader(stream);
            return await reader.ReadToEndAsync();
        }

        private double GetMetricValue(string metrics, string metricNameWithLabels)
        {
            // The `m` flag (Multiline) is crucial so that `^` matches the beginning of each line, not just the string.
            // The value can be negative for gauges, so we include `-`. The value can be in scientific notation, e.g., 1.23e-05.
            var pattern = new Regex($@"^{Regex.Escape(metricNameWithLabels)}\s+([0-9\.\-eE\+]+)", RegexOptions.Multiline);
            var match = pattern.Match(metrics);
            if (!match.Success)
            {
                return 0; // Metric not found, assume value is 0
            }
            return double.Parse(match.Groups[1].Value, System.Globalization.CultureInfo.InvariantCulture);
        }

        [Fact]
        public async Task IncrementSalesOrdersCreated_ShouldIncrementCounter_ByOne()
        {
            // Arrange
            var metricsBefore = await CollectMetricsAsync();
            var valueBefore = GetMetricValue(metricsBefore, "storia_sales_orders_created_total");

            // Act
            _sut.IncrementSalesOrdersCreated();

            // Assert
            var metricsAfter = await CollectMetricsAsync();
            var valueAfter = GetMetricValue(metricsAfter, "storia_sales_orders_created_total");
            valueAfter.Should().Be(valueBefore + 1);
        }

        [Fact]
        public async Task RecordMediatrHandlerDuration_ShouldRecordDuration_WithCorrectLabel()
        {
            // Arrange
            const string handlerName = "TestHandler";
            const double duration = 123.45;
            var sumMetricName = $"storia_mediatr_handler_duration_seconds_sum{{handler=\"{handlerName}\"}}";
            var countMetricName = $"storia_mediatr_handler_duration_seconds_count{{handler=\"{handlerName}\"}}";

            var metricsBefore = await CollectMetricsAsync();
            var sumBefore = GetMetricValue(metricsBefore, sumMetricName);
            var countBefore = GetMetricValue(metricsBefore, countMetricName);

            // Act
            _sut.RecordMediatrHandlerDuration(handlerName, duration);

            // Assert
            var metricsAfter = await CollectMetricsAsync();
            var sumAfter = GetMetricValue(metricsAfter, sumMetricName);
            var countAfter = GetMetricValue(metricsAfter, countMetricName);

            sumAfter.Should().Be(sumBefore + duration);
            countAfter.Should().Be(countBefore + 1);
        }

        [Fact]
        public async Task IncrementScriptExecution_ShouldIncrementCounter_WithCorrectLabels()
        {
            // Arrange
            const string language = "Jint";
            const string hookPoint = "before:CreateItem";
            const string status = "success";
            var metricName = $"storia_script_execution_total{{language=\"{language}\",hook_point=\"{hookPoint}\",status=\"{status}\"}}";

            var metricsBefore = await CollectMetricsAsync();
            var valueBefore = GetMetricValue(metricsBefore, metricName);

            // Act
            _sut.IncrementScriptExecution(language, hookPoint, status);

            // Assert
            var metricsAfter = await CollectMetricsAsync();
            var valueAfter = GetMetricValue(metricsAfter, metricName);
            valueAfter.Should().Be(valueBefore + 1);
        }

        [Fact]
        public async Task RecordScriptExecutionTime_ShouldRecordDuration_WithCorrectLabels()
        {
            // Arrange
            const string language = "IronPython";
            const string hookPoint = "after:UpdateItem";
            const long durationMs = 789;
            var sumMetricName = $"storia_script_execution_duration_ms_sum{{language=\"{language}\",hook_point=\"{hookPoint}\"}}";
            var countMetricName = $"storia_script_execution_duration_ms_count{{language=\"{language}\",hook_point=\"{hookPoint}\"}}";

            var metricsBefore = await CollectMetricsAsync();
            var sumBefore = GetMetricValue(metricsBefore, sumMetricName);
            var countBefore = GetMetricValue(metricsBefore, countMetricName);

            // Act
            _sut.RecordScriptExecutionTime(language, hookPoint, durationMs);

            // Assert
            var metricsAfter = await CollectMetricsAsync();
            var sumAfter = GetMetricValue(metricsAfter, sumMetricName);
            var countAfter = GetMetricValue(metricsAfter, countMetricName);

            sumAfter.Should().Be(sumBefore + durationMs);
            countAfter.Should().Be(countBefore + 1);
        }

        [Fact]
        public async Task RequestDuration_MetricShouldBeConfigured_AndAllowObservation()
        {
            // Arrange
            const string method = "GET";
            const string endpoint = "/api/v1/items";
            const double duration = 0.5;
            var sumMetricName = $"storia_http_request_duration_seconds_sum{{method=\"{method}\",endpoint=\"{endpoint}\"}}";
            var countMetricName = $"storia_http_request_duration_seconds_count{{method=\"{method}\",endpoint=\"{endpoint}\"}}";

            var metricsBefore = await CollectMetricsAsync();
            var sumBefore = GetMetricValue(metricsBefore, sumMetricName);
            var countBefore = GetMetricValue(metricsBefore, countMetricName);

            // Act
            AppMetrics.RequestDuration.WithLabels(method, endpoint).Observe(duration);

            // Assert
            var metricsAfter = await CollectMetricsAsync();
            var sumAfter = GetMetricValue(metricsAfter, sumMetricName);
            var countAfter = GetMetricValue(metricsAfter, countMetricName);

            sumAfter.Should().BeApproximately(sumBefore + duration, 0.0001);
            countAfter.Should().Be(countBefore + 1);
        }

        [Fact]
        public async Task IncrementSalesOrdersCreated_WhenCalledConcurrently_IncrementsCorrectly()
        {
            // Arrange
            const int concurrentTasks = 100;
            var metricsBefore = await CollectMetricsAsync();
            var valueBefore = GetMetricValue(metricsBefore, "storia_sales_orders_created_total");

            // Act
            var tasks = Enumerable.Range(0, concurrentTasks)
                .Select(_ => Task.Run(() => _sut.IncrementSalesOrdersCreated()));

            await Task.WhenAll(tasks);

            // Assert
            var metricsAfter = await CollectMetricsAsync();
            var valueAfter = GetMetricValue(metricsAfter, "storia_sales_orders_created_total");
            valueAfter.Should().Be(valueBefore + concurrentTasks);
        }

        [Theory]
        [InlineData(0)]
        [InlineData(double.MaxValue)]
        public async Task RecordMediatrHandlerDuration_WithEdgeCaseValues_RecordsCorrectly(double duration)
        {
            // Arrange
            const string handlerName = "EdgeCaseHandler";
            var sumMetricName = $"storia_mediatr_handler_duration_seconds_sum{{handler=\"{handlerName}\"}}";
            var countMetricName = $"storia_mediatr_handler_duration_seconds_count{{handler=\"{handlerName}\"}}";

            var metricsBefore = await CollectMetricsAsync();
            var sumBefore = GetMetricValue(metricsBefore, sumMetricName);
            var countBefore = GetMetricValue(metricsBefore, countMetricName);

            // Act
            _sut.RecordMediatrHandlerDuration(handlerName, duration);

            // Assert
            var metricsAfter = await CollectMetricsAsync();
            var sumAfter = GetMetricValue(metricsAfter, sumMetricName);
            var countAfter = GetMetricValue(metricsAfter, countMetricName);

            sumAfter.Should().Be(sumBefore + duration);
            countAfter.Should().Be(countBefore + 1);
        }

        [Fact]
        public void IncrementScriptExecution_WithNullLabel_ThrowsNotSupportedException()
        {
            // Act & Assert
            // prometheus-net client throws NotSupportedException when a label value is null.
            Assert.Throws<NotSupportedException>(() => _sut.IncrementScriptExecution("lang", null, "status"));
        }

        [Fact]
        public async Task IncrementScriptExecution_WithEmptyLabel_IncrementsCorrectly()
        {
            // Arrange
            var metricName = $"storia_script_execution_total{{language=\"lang\",hook_point=\"\",status=\"status\"}}";
            var metricsBefore = await CollectMetricsAsync();
            var valueBefore = GetMetricValue(metricsBefore, metricName);

            // Act
            // prometheus-net client allows empty labels.
            _sut.IncrementScriptExecution("lang", "", "status");

            // Assert
            var metricsAfter = await CollectMetricsAsync();
            var valueAfter = GetMetricValue(metricsAfter, metricName);
            valueAfter.Should().Be(valueBefore + 1);
        }

        [Fact]
        public async Task IncrementScriptExecution_WithDifferentLabelSets_TracksIndependently()
        {
            // Arrange
            var metricName1 = "storia_script_execution_total{language=\"Jint\",hook_point=\"before:Create\",status=\"success\"}";
            var metricName2 = "storia_script_execution_total{language=\"IronPython\",hook_point=\"after:Update\",status=\"failure\"}";

            var metricsBefore = await CollectMetricsAsync();
            var value1Before = GetMetricValue(metricsBefore, metricName1);
            var value2Before = GetMetricValue(metricsBefore, metricName2);

            // Act
            _sut.IncrementScriptExecution("Jint", "before:Create", "success");
            _sut.IncrementScriptExecution("Jint", "before:Create", "success");
            _sut.IncrementScriptExecution("IronPython", "after:Update", "failure");

            // Assert
            var metricsAfter = await CollectMetricsAsync();
            var value1After = GetMetricValue(metricsAfter, metricName1);
            var value2After = GetMetricValue(metricsAfter, metricName2);

            value1After.Should().Be(value1Before + 2);
            value2After.Should().Be(value2Before + 1);
        }
    }
}
