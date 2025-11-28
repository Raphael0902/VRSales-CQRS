namespace StorIA.Core.Application.Interfaces.Monitoring
{
    public interface IAppMetrics
    {
        void IncrementSalesOrdersCreated();
        void RecordMediatrHandlerDuration(string handlerName, double duration);
        void IncrementScriptExecution(string language, string hookPoint, string status);
        void RecordScriptExecutionTime(string language, string hookPoint, long durationMs);
    }
}
