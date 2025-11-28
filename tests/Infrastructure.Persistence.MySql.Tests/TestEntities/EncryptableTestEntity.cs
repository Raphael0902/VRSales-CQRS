using StorIA.Core.Domain.Attributes;
using StorIA.Core.Domain.Entities;

namespace StorIA.Infrastructure.Persistence.MySql.Tests.TestEntities;

public class EncryptableTestEntity : BaseEntity
{
    public string Description { get; set; } = string.Empty;

    [Encryptable("pii")]
    public string SensitiveData { get; set; } = string.Empty;
    public Guid TenantId { get; set; }
}
