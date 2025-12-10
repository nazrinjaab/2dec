using Microsoft.AspNetCore.Mvc;

namespace Proniatrue.Controllers
{
    public class ContactController : Controller
    {
        public IActionResult Contact()
        {
            return View();
        }
    }
}
