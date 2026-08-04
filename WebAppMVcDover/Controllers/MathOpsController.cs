using Microsoft.AspNetCore.Mvc;
using WebAppMVcDover.Models;

namespace WebAppMVcDover.Controllers
{
    public class MathOpsController : Controller
    {
        [HttpGet]
        public IActionResult Add()
        {
            // hard coded values for demonstration purposes
            int x = 34, y = 346, z;
            z = x + y;
            TempData["add"] = z;
            return View();
        }


        [HttpGet]  // verb which runs on load
        public IActionResult Sub()
        {
            // insted of hardcode , sub dynamically
            TempData["sub"] = "Subtraction will be displayed here";
            return View();
        }

        [HttpPost]  // which runs on submit
        public IActionResult Sub(int num1, int num2)
        {
            // insted of hardcode , sub dynamically
            int z = num1 - num2;
            TempData["sub"] = "On submit:" + z;
            return View();
        }


        [HttpGet]
        public IActionResult Mul()
        {
            return View();
        }
        [HttpPost]
        public IActionResult Mul(Values data)
        {
            // x & y 
            int z = data.x * data.y;
            TempData["mul"] = z;
            return View();
        }


        [HttpGet]
        public IActionResult Div()
        {
            return View();
        }
        [HttpPost]
        public IActionResult Div(Values data)
        {
            // x & y 
            int z = data.x / data.y;
            TempData["div"] = z;
            return View();
        }
    }
}
