using System;

namespace StorIA.Core.Domain.Events
{
    /// <summary>
    /// Event raised when the value of a custom field is updated.
    /// </summary>
    /// <param name="AggregateId">The identifier of the entity owning the field.</param>
    /// <param name="FieldValueId">The unique identifier of the field value record.</param>
    /// <param name="FieldName">The name of the custom field.</param>
    /// <param name="Value">The new value assigned to the field.</param>
    public record FieldValueUpdatedEvent(
        Guid AggregateId,
        Guid FieldValueId,
        string FieldName,
        object Value
    ) : DomainEventBase(AggregateId);
}
