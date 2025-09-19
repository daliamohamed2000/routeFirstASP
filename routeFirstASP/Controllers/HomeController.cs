using Microsoft.AspNetCore.Mvc;

namespace routeFirstASP.Controllers
{
    public class HomeController : Controller
    {
        //master action
        //view home
        //views => home => index.cshtml
        public IActionResult Index()
        {
            return View();//return view with the name of the action[view => index.cshtml]
            //return View("dalia");//return view named dalia
            //return View(new Movie());
            //return View("dalia", new Movie());
        }
        public IActionResult Privacy()
        {
            return View();
        }
        public IActionResult ContactUs()
        {
            return View();
        }
        public IActionResult AboutUs()
        {
            return View();
        }
    }
}
