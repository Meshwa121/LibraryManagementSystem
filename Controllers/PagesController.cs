using LibraryManagement.Filters;
using Microsoft.AspNetCore.Mvc;

namespace LibraryManagement.Controllers
{
    [RequireLogin]
    public class PagesController : Controller
    {
        public IActionResult ComingSoon(string section)
        {
            ViewBag.Section = section;
            return View();
        }

        public IActionResult About()
        {
            return View();
        }
    }
}