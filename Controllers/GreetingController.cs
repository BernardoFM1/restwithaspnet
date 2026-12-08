using Microsoft.AspNetCore.Mvc;
using RESTWITHASPNET10.Model;

namespace RESTWITHASPNET10.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class GreetingController : ControllerBase
    {
        private static long _counter = 0;
        private static readonly string _template = "Hello, {0}";
        [HttpGet]
        public Greeting Get([FromQuery] string name = "World")
        {
            var id = Interlocked.Increment(ref _counter);
            var complete = string.Format(_template, name);

            return new Greeting(id, complete);

        }
        
        
    }
}
