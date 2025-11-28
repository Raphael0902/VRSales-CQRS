using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using FluentAssertions;
using Moq;
using Nest;
using Newtonsoft.Json.Linq;
using StorIA.Core.Application.DTOs;
using Xunit;

namespace StorIA.Infrastructure.Search.Elasticsearch.Tests
{
    public class ElasticsearchSearchRepositoryTests
    {
        private readonly Mock<IElasticClient> _mockElasticClient;
        private readonly ElasticsearchSearchRepository<TestDocument> _repository;

        public class TestDocument
        {
            public string Id { get; set; } = Guid.NewGuid().ToString();
            public string Content { get; set; } = string.Empty;
        }

        public ElasticsearchSearchRepositoryTests()
        {
            _mockElasticClient = new Mock<IElasticClient>();
            _repository = new ElasticsearchSearchRepository<TestDocument>(_mockElasticClient.Object);
        }

        private string SerializeSearchDescriptor(Func<SearchDescriptor<TestDocument>, ISearchRequest> selector)
        {
            var client = new ElasticClient(new ConnectionSettings(new Uri("http://localhost:9200")));
            var request = selector(new SearchDescriptor<TestDocument>());
            using var stream = new MemoryStream();
            client.RequestResponseSerializer.Serialize(request, stream);
            return Encoding.UTF8.GetString(stream.ToArray());
        }

        [Fact]
        public async Task IndexAsync_ShouldCallIndexDocumentAsync_WithCorrectDocument()
        {
            // Arrange
            var document = new TestDocument { Content = "Test content" };
            _mockElasticClient.Setup(c => c.IndexDocumentAsync(document, It.IsAny<CancellationToken>()))
                .ReturnsAsync(new IndexResponse());

            // Act
            await _repository.IndexAsync(document);

            // Assert
            _mockElasticClient.Verify(c => c.IndexDocumentAsync(document, It.IsAny<CancellationToken>()), Times.Once);
        }

        [Fact]
        public async Task DeleteAsync_ShouldCallDeleteAsync_WithCorrectId()
        {
            // Arrange
            var documentId = "test-id";
            _mockElasticClient.Setup(c => c.DeleteAsync<TestDocument>(documentId, null, It.IsAny<CancellationToken>()))
                .ReturnsAsync(new DeleteResponse());

            // Act
            await _repository.DeleteAsync(documentId);

            // Assert
            _mockElasticClient.Verify(c => c.DeleteAsync<TestDocument>(documentId, null, It.IsAny<CancellationToken>()), Times.Once);
        }

        [Fact]
        public async Task SearchAsync_WithValidQuery_ShouldReturnPagedResult()
        {
            // Arrange
            var query = "search term";
            var page = 1;
            var pageSize = 10;
            var documents = new List<TestDocument> { new TestDocument { Content = "A document matching search term" } };
            var mockSearchResponse = new Mock<ISearchResponse<TestDocument>>();
            mockSearchResponse.Setup(r => r.Documents).Returns(documents);
            mockSearchResponse.Setup(r => r.Total).Returns(1);

            _mockElasticClient.Setup(c => c.SearchAsync<TestDocument>(It.IsAny<Func<SearchDescriptor<TestDocument>, ISearchRequest>>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync(mockSearchResponse.Object);

            // Act
            var result = await _repository.SearchAsync(query, page, pageSize);

            // Assert
            result.Should().NotBeNull();
            result.Items.Should().HaveCount(1);
            result.TotalCount.Should().Be(1);
            result.PageNumber.Should().Be(page);
            result.PageSize.Should().Be(pageSize);
            result.Items.Should().BeEquivalentTo(documents);
        }

        [Fact]
        public async Task SearchAsync_ShouldConstructCorrectSearchRequest()
        {
            // Arrange
            var query = "search term";
            var page = 2;
            var pageSize = 15;
            var from = (page - 1) * pageSize;

            Func<SearchDescriptor<TestDocument>, ISearchRequest>? capturedSelector = null;
            var mockSearchResponse = new Mock<ISearchResponse<TestDocument>>();
            mockSearchResponse.Setup(r => r.Documents).Returns(new List<TestDocument>());
            mockSearchResponse.Setup(r => r.Total).Returns(0);

            _mockElasticClient.Setup(c => c.SearchAsync<TestDocument>(It.IsAny<Func<SearchDescriptor<TestDocument>, ISearchRequest>>(), It.IsAny<CancellationToken>()))
                .Callback<Func<SearchDescriptor<TestDocument>, ISearchRequest>, CancellationToken>((selector, ct) => capturedSelector = selector)
                .ReturnsAsync(mockSearchResponse.Object);

            // Act
            await _repository.SearchAsync(query, page, pageSize);

            // Assert
            capturedSelector.Should().NotBeNull();
            var jsonRequest = SerializeSearchDescriptor(capturedSelector!);
            var queryObject = JObject.Parse(jsonRequest);

            queryObject["from"]!.Value<int>().Should().Be(from);
            queryObject["size"]!.Value<int>().Should().Be(pageSize);
            queryObject["query"]!["multi_match"]!["query"]!.Value<string>().Should().Be(query);
            queryObject["query"]!["multi_match"]!["fuzziness"]!.Value<string>().Should().Be("AUTO");
        }
    }
}
