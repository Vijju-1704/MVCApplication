namespace ServiceLifetimeDemo.Services
{
    public class SingletonService : ISingletonService
    {
        public Guid OperationId { get; }

        public SingletonService()
        {
            OperationId = Guid.NewGuid();
        }

        public string GetServiceInfo()
        {
            return $"Singleton Service - Single instance for application lifetime. ID: {OperationId}";
        }
    }
}