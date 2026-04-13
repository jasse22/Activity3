using Microsoft.AspNetCore.Mvc;

namespace Activity3.Controllers
{
    public class HomeController : Controller
    {
        // This opens the Dashboard (Index.cshtml)
        public IActionResult Index()
        {
            return View();
        }

        // This opens the Form page (Create.cshtml)
        public IActionResult Create()
        {
            return View();
        }

        // This opens the Table page (List.cshtml)
        public IActionResult List()
        {
            return View();
        }
    }
}