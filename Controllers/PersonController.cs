using Microsoft.AspNetCore.Mvc;

namespace RESTWITHASPNET10.Controllers
{
    public class PersonController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
