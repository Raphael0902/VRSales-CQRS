using StorIA.Core.Domain.Entities;

namespace StorIA.Infrastructure.Persistence.MySql.Tests.TestEntities;

public class TestEntity : BaseEntity
{
    public string Name { get; set; } = string.Empty;
    public Guid TenantId { get; set; }
}
