namespace ServiceLifetimeDemo.Services
{
    public interface ITransientService
    {
        Guid OperationId { get; }
        string GetServiceInfo();
    }
}