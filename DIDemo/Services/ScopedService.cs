namespace DIDemo.Services
{
    public interface IScopedService
    {
        string GetId();
        string GetMessage();
        void IncrementCounter();
        int GetCounter();
    }
    public class ScopedService:IScopedService
    {
        private readonly string _id;
        private readonly DateTime _createdAt;
        private int _counter = 0;

        public ScopedService()
        {
            _id = Guid.NewGuid().ToString()[..8];
            _createdAt = DateTime.Now;
            Console.WriteLine($"SCOPED created - ID: {_id} at {_createdAt:HH:mm:ss.fff}");
        }

        public string GetId() => _id;

        public string GetMessage() => $"I'm SCOPED with ID: {_id} (Counter: {_counter})";

        public void IncrementCounter() => _counter++;

        public int GetCounter() => _counter;
    }
}
