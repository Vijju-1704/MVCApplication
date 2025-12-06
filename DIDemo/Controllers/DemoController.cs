using DIDemo.Services;
using Microsoft.AspNetCore.Mvc;

namespace DIDemo.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class DemoController : ControllerBase
    {
        // All three services injected through constructor
        private readonly ITransientService _transient1;
        private readonly ITransientService _transient2;
        private readonly IScopedService _scoped1;
        private readonly IScopedService _scoped2;
        private readonly ISingletonService _singleton1;
        private readonly ISingletonService _singleton2;

        public DemoController(
            ITransientService transient1,
            ITransientService transient2,
            IScopedService scoped1,
            IScopedService scoped2,
            ISingletonService singleton1,
            ISingletonService singleton2)
        {
            _transient1 = transient1;
            _transient2 = transient2;
            _scoped1 = scoped1;
            _scoped2 = scoped2;
            _singleton1 = singleton1;
            _singleton2 = singleton2;

            Console.WriteLine($"\nDemoController created at {DateTime.Now:HH:mm:ss.fff}");
        }

        // Endpoint 1: Show all service IDs
        [HttpGet("show-ids")]
        public IActionResult ShowIds()
        {
            return Ok(new
            {
                message = "Compare the IDs to see the difference!",
                transient = new
                {
                    instance1 = _transient1.GetId(),
                    instance2 = _transient2.GetId(),
                    explanation = "Different IDs = Different instances"
                },
                scoped = new
                {
                    instance1 = _scoped1.GetId(),
                    instance2 = _scoped2.GetId(),
                    explanation = "Same IDs = Same instance within this request"
                },
                singleton = new
                {
                    instance1 = _singleton1.GetId(),
                    instance2 = _singleton2.GetId(),
                    explanation = "Same IDs = Same instance across ALL requests"
                }
            });
        }

        // Endpoint 2: Test counters
        [HttpGet("test-counters")]
        public IActionResult TestCounters()
        {
            // Increment all counters
            _scoped1.IncrementCounter();
            _scoped2.IncrementCounter();  // Should affect same instance
            _singleton1.IncrementCounter();
            _singleton2.IncrementCounter();  // Should affect same instance

            return Ok(new
            {
                scoped = new
                {
                    counter = _scoped1.GetCounter(),
                    explanation = "Counter increments within THIS request only"
                },
                singleton = new
                {
                    counter = _singleton1.GetCounter(),
                    explanation = "Counter KEEPS GROWING across all requests!"
                }
            });
        }

        // Endpoint 3: Show all singleton requests
        [HttpGet("singleton-history")]
        public IActionResult GetSingletonHistory()
        {
            _singleton1.IncrementCounter();

            return Ok(new
            {
                message = "Singleton remembers ALL requests!",
                totalRequests = _singleton1.GetCounter(),
                allRequests = _singleton1.GetAllRequests()
            });
        }

        // Endpoint 4: Compare all
        [HttpGet("compare-all")]
        public IActionResult CompareAll()
        {
            return Ok(new
            {
                explanation = new
                {
                    transient = "Brand new every time - see different IDs",
                    scoped = "One per request - same IDs in this request, different in next request",
                    singleton = "One forever - always same ID"
                },
                currentState = new
                {
                    transient = new
                    {
                        id1 = _transient1.GetId(),
                        id2 = _transient2.GetId(),
                        match = _transient1.GetId() == _transient2.GetId() ? "NO" : "Different"
                    },
                    scoped = new
                    {
                        id1 = _scoped1.GetId(),
                        id2 = _scoped2.GetId(),
                        match = _scoped1.GetId() == _scoped2.GetId() ? "YES" : "Different"
                    },
                    singleton = new
                    {
                        id1 = _singleton1.GetId(),
                        id2 = _singleton2.GetId(),
                        match = _singleton1.GetId() == _singleton2.GetId() ? "YES" : " Different"
                    }
                }
            });
        }

        // Endpoint 5: Action Injection Demo
        [HttpGet("action-injection")]
        public IActionResult ActionInjectionDemo(
            [FromServices] ITransientService actionTransient)
        {
            return Ok(new
            {
                message = "This service was injected directly into the action!",
                actionInjectedId = actionTransient.GetId(),
                constructorInjectedId = _transient1.GetId(),
                areSame = actionTransient.GetId() == _transient1.GetId() ? "YES (unlikely)" : "NO (different instances)"
            });
        }
    }
}
