using Xunit;
using FluentAssertions;
using StorIA.Core.Domain.Entities;

namespace StorIA.Core.Domain.Tests.ValueObjects
{
    public class AddressTests
    {
        [Fact]
        public void Two_Addresses_With_Same_Values_Should_Be_Equal()
        {
            // Arrange
            var address1 = new Address("123 Main St", "Anytown", "CA", "12345", "USA");
            var address2 = new Address("123 Main St", "Anytown", "CA", "12345", "USA");

            // Assert
            address1.Should().Be(address2);
            (address1 == address2).Should().BeTrue();
            address1.GetHashCode().Should().Be(address2.GetHashCode());
        }

        [Theory]
        [InlineData("456 Other St", "Anytown", "CA", "12345", "USA")] // Different Street
        [InlineData("123 Main St", "Otherville", "CA", "12345", "USA")] // Different City
        [InlineData("123 Main St", "Anytown", "NY", "12345", "USA")] // Different State
        [InlineData("123 Main St", "Anytown", "CA", "67890", "USA")] // Different PostalCode
        [InlineData("123 Main St", "Anytown", "CA", "12345", "Canada")] // Different Country
        public void Two_Addresses_With_Different_Values_Should_Not_Be_Equal(string street, string city, string state, string postalCode, string country)
        {
            // Arrange
            var address1 = new Address("123 Main St", "Anytown", "CA", "12345", "USA");
            var address2 = new Address(street, city, state, postalCode, country);

            // Assert
            address1.Should().NotBe(address2);
            (address1 != address2).Should().BeTrue();
        }

        [Fact]
        public void Address_Should_Be_Unequal_To_Null()
        {
            // Arrange
            var address = new Address("123 Main St", "Anytown", "CA", "12345", "USA");

            // Assert
            address.Should().NotBeNull();
            (address == null).Should().BeFalse();
            (null == address).Should().BeFalse();
        }

        [Fact]
        public void Two_Null_Addresses_Should_Be_Equal()
        {
            // Arrange
            Address address1 = null;
            Address address2 = null;

            // Assert
            (address1 == address2).Should().BeTrue();
        }
    }
}
