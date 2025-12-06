namespace ServiceLifetimeDemo.Services
{
    public interface ISingletonService
    {
        Guid OperationId { get; }
        string GetServiceInfo();
    }
}