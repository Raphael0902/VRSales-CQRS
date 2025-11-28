using System;
using Xunit;
using FluentAssertions;
using StorIA.Core.Domain.Entities.Aggregates;

namespace StorIA.Core.Domain.Tests.Aggregates
{
    public class PolicyTests
    {
        private readonly Guid _tenantId = Guid.NewGuid();

        [Fact]
        public void Create_Should_Create_Inactive_Policy_With_Version_1()
        {
            // Arrange
            var name = "Read Policy";
            var description = "Allows reading resources.";
            var content = "package main; default allow = false";

            // Act
            var policy = Policy.Create(_tenantId, name, description, content);

            // Assert
            policy.TenantId.Should().Be(_tenantId);
            policy.Name.Should().Be(name);
            policy.Description.Should().Be(description);
            policy.Content.Should().Be(content);
            policy.Version.Should().Be(1);
            policy.IsActive.Should().BeFalse();
        }

        [Fact]
        public void Update_Should_Increment_Version_And_Deactivate_Policy()
        {
            // Arrange
            var policy = Policy.Create(_tenantId, "name", "desc", "content");
            policy.Publish(); // Make it active first
            var newDescription = "New description";
            var newContent = "package main; default allow = true";

            // Act
            policy.Update(newDescription, newContent);

            // Assert
            policy.Description.Should().Be(newDescription);
            policy.Content.Should().Be(newContent);
            policy.Version.Should().Be(2);
            policy.IsActive.Should().BeFalse();
        }

        [Fact]
        public void Publish_When_Inactive_Should_Activate_Policy()
        {
            // Arrange
            var policy = Policy.Create(_tenantId, "name", "desc", "content");

            // Act
            policy.Publish();

            // Assert
            policy.IsActive.Should().BeTrue();
        }

        [Fact]
        public void Publish_When_Already_Active_Should_Do_Nothing()
        {
            // Arrange
            var policy = Policy.Create(_tenantId, "name", "desc", "content");
            policy.Publish();
            var lastUpdated = policy.UpdatedAt;

            // Act
            policy.Publish();

            // Assert
            policy.IsActive.Should().BeTrue();
            policy.UpdatedAt.Should().Be(lastUpdated);
        }

        [Fact]
        public void Deactivate_When_Active_Should_Deactivate_Policy()
        {
            // Arrange
            var policy = Policy.Create(_tenantId, "name", "desc", "content");
            policy.Publish();

            // Act
            policy.Deactivate();

            // Assert
            policy.IsActive.Should().BeFalse();
        }

        [Fact]
        public void Deactivate_When_Already_Inactive_Should_Do_Nothing()
        {
            // Arrange
            var policy = Policy.Create(_tenantId, "name", "desc", "content");
            var lastUpdated = policy.UpdatedAt;

            // Act
            policy.Deactivate();

            // Assert
            policy.IsActive.Should().BeFalse();
            policy.UpdatedAt.Should().Be(lastUpdated);
        }
    }
}
