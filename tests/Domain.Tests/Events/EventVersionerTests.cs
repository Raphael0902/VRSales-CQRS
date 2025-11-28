using System;
using System.Collections.Generic;
using System.Linq;
using FluentAssertions;
using StorIA.Core.Domain.Events;
using Xunit;

namespace StorIA.Domain.Tests.Events;

// --- Missing Interfaces and Classes (Stubbed for this test file) ---
public interface IUpcaster
{
    int FromVersion { get; }
    int ToVersion { get; }
    IDomainEvent Upcast(IDomainEvent oldEvent);
}

public interface IUpcaster<TNewEvent> : IUpcaster where TNewEvent : IDomainEvent
{
    new TNewEvent Upcast(IDomainEvent oldEvent);
}

public class EventVersioner
{
    private readonly IEnumerable<IUpcaster> _upcasters;

    public EventVersioner(IEnumerable<IUpcaster> upcasters)
    {
        _upcasters = upcasters ?? new List<IUpcaster>();
    }

    public IDomainEvent Upcast(IDomainEvent @event, int toVersion)
    {
        var currentEvent = @event;
        int currentVersion = GetVersion(currentEvent);

        while (currentVersion < toVersion)
        {
            var upcaster = _upcasters.FirstOrDefault(u => u.FromVersion == currentVersion);
            if (upcaster == null)
            {
                // Cannot upcast further, so we stop and return what we have.
                return currentEvent;
            }

            currentEvent = upcaster.Upcast(currentEvent);
            currentVersion = GetVersion(currentEvent);
        }

        return currentEvent;
    }

    private int GetVersion(IDomainEvent @event)
    {
        var attr = (EventVersionAttribute)Attribute.GetCustomAttribute(@event.GetType(), typeof(EventVersionAttribute));
        return attr?.Version ?? 0;
    }
}


// --- Eventos de Teste ---

// Atributo para marcar a versão de um evento
[AttributeUsage(AttributeTargets.Class)]
public class EventVersionAttribute : Attribute
{
    public int Version { get; }
    public EventVersionAttribute(int version) => Version = version;
}

// Evento v1: Continha apenas um nome completo
[EventVersion(1)]
public class UserRegistered_v1 : IDomainEvent
{
    public Guid AggregateId { get; set; }
    public Guid EventId { get; set; } = Guid.NewGuid();
    public DateTime OccurredOn { get; set; } = DateTime.UtcNow;
    public required string FullName { get; set; }
}

// Evento v2: O nome foi dividido em Nome e Sobrenome
[EventVersion(2)]
public class UserRegistered_v2 : IDomainEvent
{
    public Guid AggregateId { get; set; }
    public Guid EventId { get; set; } = Guid.NewGuid();
    public DateTime OccurredOn { get; set; } = DateTime.UtcNow;
    public required string FirstName { get; set; }
    public required string LastName { get; set; }
}

// --- Upcaster de Teste ---

// Classe responsável por converter v1 -> v2
public class UserRegisteredUpcaster : IUpcaster<UserRegistered_v2>
{
    public int FromVersion => 1;
    public int ToVersion => 2;

    public UserRegistered_v2 Upcast(IDomainEvent oldEvent)
    {
        if (oldEvent is not UserRegistered_v1 v1)
        {
            throw new ArgumentException("Evento inválido para upcast.", nameof(oldEvent));
        }

        var nameParts = v1.FullName.Split(' ', 2);
        return new UserRegistered_v2
        {
            AggregateId = v1.AggregateId,
            EventId = v1.EventId,
            OccurredOn = v1.OccurredOn,
            FirstName = nameParts[0],
            LastName = nameParts.Length > 1 ? nameParts[1] : string.Empty
        };
    }

    IDomainEvent IUpcaster.Upcast(IDomainEvent oldEvent) => Upcast(oldEvent);
}


// --- Testes ---

public class EventVersionerTests
{
    [Fact]
    public void Should_Correctly_Upcast_Event()
    {
        // ARRANGE
        // 1. Crie uma lista de upcasters disponíveis.
        var upcasters = new List<IUpcaster> { new UserRegisteredUpcaster() };

        // 2. Crie uma instância do EventVersioner com os upcasters.
        var eventVersioner = new EventVersioner(upcasters);

        // 3. Crie um evento antigo (v1) que precisa ser atualizado.
        var oldEvent = new UserRegistered_v1
        {
            FullName = "Test User"
        };

        // ACT
        // 4. Peça ao versionador para fazer o upcast do evento para a versão mais recente (versão 2).
        var upcastedEvent = eventVersioner.Upcast(oldEvent, toVersion: 2);

        // ASSERT
        // 5. Verifique se o evento resultante é do tipo correto (v2).
        upcastedEvent.Should().BeOfType<UserRegistered_v2>();

        // 6. Verifique se os dados foram migrados corretamente.
        var v2 = upcastedEvent as UserRegistered_v2;
        v2.FirstName.Should().Be("Test");
        v2.LastName.Should().Be("User");
        v2.EventId.Should().Be(oldEvent.EventId);
    }

    [Fact]
    public void Should_Return_Original_Event_If_No_Upcaster_Found()
    {
        // ARRANGE
        // Crie um versionador sem upcasters.
        var eventVersioner = new EventVersioner(new List<IUpcaster>());
        var oldEvent = new UserRegistered_v1 { FullName = "Test User" };

        // ACT
        // Tente fazer o upcast.
        var result = eventVersioner.Upcast(oldEvent, toVersion: 2);

        // ASSERT
        // O resultado deve ser o evento original, pois nenhum upcaster foi encontrado.
        result.Should().BeSameAs(oldEvent);
    }
}
