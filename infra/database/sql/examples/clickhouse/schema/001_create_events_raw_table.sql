-- Filename: 001_create_events_raw_table.sql
-- Description: Creates the raw events table for the analytics plane.

CREATE TABLE IF NOT EXISTS events_raw
(
    -- A unique identifier for the event, typically from the domain event itself.
    EventId UUID,

    -- The .NET type name of the domain event (e.g., "TenantCreatedEvent").
    EventType String,

    -- Timestamp when the event occurred in the source system.
    OccurredOn DateTime64(3, 'UTC'),

    -- The full JSON payload of the event.
    RawEvent String,

    -- Timestamp when the event was ingested into ClickHouse.
    IngestedAt DateTime64(3, 'UTC') DEFAULT now()

) ENGINE = MergeTree()
ORDER BY (OccurredOn, EventType);
