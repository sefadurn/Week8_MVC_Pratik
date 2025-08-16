using Microsoft.AspNetCore.Mvc;

namespace Week8_MVC_Pratik.Controllers
{

    // Sitenin genel işlerinin yönetileceği controller --> Anasayaf, Hakkında, İletişim vb.
    public class HomeController : Controller
    {
        public IActionResult MainPage()
        {
            return View("Index");
        }

        public IActionResult About()
        {
            return View();
        }
    }
}
