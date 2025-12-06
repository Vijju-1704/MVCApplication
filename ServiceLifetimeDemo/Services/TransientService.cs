namespace ServiceLifetimeDemo.Services
{
    public class TransientService : ITransientService
    {
        public Guid OperationId { get; }

        public TransientService()
        {
            OperationId = Guid.NewGuid();
        }

        public string GetServiceInfo()
        {
            return $"Transient Service - New instance created each time. ID: {OperationId}";
        }
    }
}