# Redis Examples

This directory provides command examples for Redis, which is used for caching in the Storia-LITE application.

## Contents

-   `commands/`: Contains text files with Redis commands that demonstrate the application's caching patterns, based on the `RedisCacheService.cs`.
    -   `001_caching_operations.txt`: Shows the basic `SET`, `GET`, `DEL`, and `INCR` commands used for managing cached objects.
    -   `002_prefix_invalidation.txt`: Explains how prefix-based invalidation is done, highlighting the difference between the `KEYS` and `SCAN` commands and warning about production use.

-   `utils/`: Can contain utility scripts, such as a script to flush the cache for a specific tenant or to monitor cache hit/miss ratios.
