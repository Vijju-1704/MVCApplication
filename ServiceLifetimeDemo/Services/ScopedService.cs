namespace ServiceLifetimeDemo.Services
{
    public class ScopedService : IScopedService
    {
        public Guid OperationId { get; }

        public ScopedService()
        {
            OperationId = Guid.NewGuid();
        }

        public string GetServiceInfo()
        {
            return $"Scoped Service - One instance per request. ID: {OperationId}";
        }
    }
}