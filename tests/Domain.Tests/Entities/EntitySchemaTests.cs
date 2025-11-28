using System;
using System.Linq;
using Xunit;
using FluentAssertions;
using StorIA.Core.Domain.Entities;

namespace StorIA.Core.Domain.Tests.Entities
{
    public class EntitySchemaTests
    {
        private readonly Guid _tenantId = Guid.NewGuid();

        [Fact]
        public void Constructor_With_Valid_Parameters_Should_Create_Schema()
        {
            // Arrange
            var name = "Product";
            var description = "Represents a product in the catalog.";

            // Act
            var schema = new EntitySchema(_tenantId, name, description);

            // Assert
            schema.Id.Should().NotBeEmpty();
            schema.TenantId.Should().Be(_tenantId);
            schema.Name.Should().Be(name);
            schema.Description.Should().Be(description);
            schema.Version.Should().Be(1);
            schema.FieldDefinitions.Should().NotBeNull();
            schema.FieldDefinitions.Should().BeEmpty();
        }
    }

    public class FieldDefinitionTests
    {
        private readonly Guid _tenantId = Guid.NewGuid();
        private readonly Guid _schemaId = Guid.NewGuid();

        [Fact]
        public void Constructor_With_Valid_Parameters_Should_Create_FieldDefinition()
        {
            // Arrange
            var name = "Color";
            var type = DataType.String;
            var isRequired = true;

            // Act
            var fieldDef = new FieldDefinition(_tenantId, _schemaId, name, type, isRequired);

            // Assert
            fieldDef.Id.Should().NotBeEmpty();
            fieldDef.TenantId.Should().Be(_tenantId);
            fieldDef.EntitySchemaId.Should().Be(_schemaId);
            fieldDef.Name.Should().Be(name);
            fieldDef.Type.Should().Be(type);
            fieldDef.IsRequired.Should().Be(isRequired);
            fieldDef.ParentId.Should().BeNull();
            fieldDef.Children.Should().NotBeNull();
            fieldDef.Children.Should().BeEmpty();
        }
    }
}
