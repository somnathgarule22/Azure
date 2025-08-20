using Microsoft.AspNetCore.Mvc;

namespace Azure.Controllers
{
    public class SampleController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
