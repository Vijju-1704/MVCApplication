namespace ServiceLifetimeDemo.Services
{
    public interface IScopedService
    {
        Guid OperationId { get; }
        string GetServiceInfo();
    }
}