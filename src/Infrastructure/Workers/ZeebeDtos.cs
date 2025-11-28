using System.Text.Json;

namespace StorIA.Infrastructure.Workers;

public record ActivatedJobsResponse(ZeebeJob[] jobs);

public record ZeebeJob(
    long key,
    string type,
    long processInstanceKey,
    string bpmnProcessId,
    int processDefinitionVersion,
    long processDefinitionKey,
    string elementInstanceId,
    long elementInstanceKey,
    string worker,
    int retries,
    long deadline,
    JsonElement variables
);
