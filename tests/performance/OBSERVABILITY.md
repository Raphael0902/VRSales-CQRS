# Performance Testing & Observability Guide

## 1. Philosophy

Performance test results are not just pass/fail metrics; they are diagnostic tools. A high latency number from a k6 test tells you *what* is slow. Observability tools, such as Application Performance Monitoring (APM), tell you *why*. This guide outlines how to correlate k6 results with application metrics to pinpoint and resolve performance bottlenecks.

## 2. The Performance Diagnostics Workflow

When a performance test fails a threshold or shows a significant regression, follow this workflow:

### Step 1: Analyze the k6 Output

The k6 summary table is your starting point. Identify:
- **Which endpoint is failing?** Look at the `http_req_duration` for individual URLs.
- **What is the nature of the failure?**
    - **High Latency (`p(95)`, `p(99)`):** The application is slow under load.
    - **High Error Rate (`http_req_failed`):** The application is breaking under load. This is often more critical than latency.
- **What type of load is causing the failure?** Is it during a specific stage of a `ramping-vus` test? This can indicate at what level of concurrency the system starts to degrade.

### Step 2: Correlate with APM Traces

With the problematic endpoint and timeframe identified, pivot to your APM tool (e.g., OpenTelemetry with Jaeger/Zipkin, Datadog, New Relic).

1.  **Filter Traces:** Filter the distributed traces for the specific endpoint (`http.route`) and time window of the test run.
2.  **Identify Slow Spans:** Look at the trace waterfall view. Find the spans that are taking the most time. Common culprits include:
    - **Database Queries (`db.statement`):**
        - A single, long-running query.
        - The "N+1 query" problem, where many small, fast queries are executed in a loop.
    - **External HTTP Calls:** A downstream service is slow.
    - **CPU-Intensive Operations:** A specific function in the code is consuming a lot of CPU time.
3.  **Examine Span Details:** Click on the slow spans to get more context.
    - For database spans, the APM should show the full SQL query. You can then run this query through `EXPLAIN ANALYZE` to check its execution plan for missing indexes or inefficient joins.
    - For application code spans, you can see the exact function or method that is slow.

### Step 3: Analyze System-Level Metrics

Correlate the test run with system-level metrics for the API and database containers.

- **CPU Utilization:**
    - **API Container:** Is the CPU pegged at 100%? This indicates a CPU-bound application. Look at the traces for CPU-intensive work.
    - **Database Container:** Is the database CPU high? This points to inefficient queries or a need for more database resources.
- **Memory Usage:**
    - **API Container:** Is memory usage constantly increasing and never going down (a memory leak)? Are there frequent, long Garbage Collection (GC) pauses?
    - **Database Container:** Does the database have enough memory for its buffer pool/cache?
- **Network I/O:** Is the network saturated? This is less common but can be a bottleneck.
- **Disk I/O:** Is the database performing a lot of slow disk reads? This could indicate that indexes and data don't fit in memory.

## 3. Example Scenario

**Problem:** The `sales-flow.ts` test shows that `group_duration{group:::04. Create Sales Order}` has jumped from 500ms to 2500ms.

**Workflow:**
1.  **k6 Output:** Confirms the slowdown is in the `POST /api/sales/orders/from-quote/{quoteId}` request.
2.  **APM Traces:**
    - You filter for traces matching that endpoint during the test run.
    - You find a trace that is 2.5s long. The waterfall view shows that a `SELECT` statement on the `Quotes` table is taking 2.3s.
    - You inspect the `db.statement` tag and find the query: `SELECT * FROM "Quotes" WHERE "Id" = @p0 AND "Status" = 'Accepted'`.
3.  **System Metrics & Analysis:**
    - You check the database container's metrics and see high disk I/O.
    - You run `EXPLAIN ANALYZE` on the slow query and discover it's doing a full table scan because there is no index on the `Status` column.
4.  **Solution:**
    - You add a database migration to create an index on `("Id", "Status")` in the `Quotes` table.
    - You re-run the performance test, and the latency for the step drops back to ~500ms. The bottleneck is resolved.

By following this process, you move from "the test is slow" to "the test is slow because of a missing index on the Quotes table," which is an actionable engineering insight.