namespace DIDemo.Services
{
    public interface ISingletonService
    {
        string GetId();
        string GetMessage();
        void IncrementCounter();
        int GetCounter();
        List<string> GetAllRequests();
    }
    public class SingletonService:ISingletonService
    {
        private readonly string _id;
        private readonly DateTime _createdAt;
        private int _counter = 0;
        private readonly List<string> _requests = new();

        public SingletonService()
        {
            _id = Guid.NewGuid().ToString()[..8];
            _createdAt = DateTime.Now;
            Console.WriteLine($"SINGLETON created - ID: {_id} at {_createdAt:HH:mm:ss.fff}");
        }

        public string GetId() => _id;

        public string GetMessage() => $"I'm SINGLETON with ID: {_id} (Total requests: {_counter})";

        public void IncrementCounter()
        {
            _counter++;
            _requests.Add($"Request #{_counter} at {DateTime.Now:HH:mm:ss.fff}");
        }

        public int GetCounter() => _counter;

        public List<string> GetAllRequests() => _requests;
    }
}
