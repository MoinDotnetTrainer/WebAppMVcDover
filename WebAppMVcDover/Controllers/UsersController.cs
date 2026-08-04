using Microsoft.AspNetCore.Mvc;

namespace WebAppMVcDover.Controllers
{
    public class UsersController : Controller
    {
        // methods
        public void Add() { }
        public int sub()
        {
            return 1;
        }

        // Action methods
        //return type
        public IActionResult getdate()
        {
            return View();
        }



        // not only returns a view 
        // also performs a businesslogic
        public IActionResult Currentdate()
        {
            TempData["res"] = System.DateTime.Now.ToLongDateString();

            TempData["info"] ="This is a sample of TempData";
            return View();
        }

        public IActionResult Addition() {
            int x = 34, y = 45, z;
            z = x + y;
            TempData["res"] = z;
            return View();
        }
    }
}
