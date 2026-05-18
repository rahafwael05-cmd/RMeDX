using Microsoft.AspNetCore.Mvc;

namespace MeDX.Controllers
{
    public class PatientsController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
