namespace DIDemo.Services
{
    public interface ITransientService
    {
        string GetId();
        string GetMessage();
    }
    public class TransientService : ITransientService
    {
        private readonly string _id;
        private readonly DateTime _createdAt;

        public TransientService()
        {
            _id = Guid.NewGuid().ToString()[..8];
            _createdAt = DateTime.Now;
            Console.WriteLine($"TRANSIENT created - ID: {_id} at {_createdAt:HH:mm:ss.fff}");
        }

        public string GetId() => _id;

        public string GetMessage() => $"I'm TRANSIENT with ID: {_id}";
    }
}
