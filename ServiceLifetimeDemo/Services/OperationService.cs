namespace ServiceLifetimeDemo.Services
{
    public class OperationService
    {
        public ITransientService TransientService { get; }
        public IScopedService ScopedService { get; }
        public ISingletonService SingletonService { get; }

        public OperationService(
            ITransientService transientService,
            IScopedService scopedService,
            ISingletonService singletonService)
        {
            TransientService = transientService;
            ScopedService = scopedService;
            SingletonService = singletonService;
        }
    }
}