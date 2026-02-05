using Microsoft.AspNetCore.Mvc;
using Student.Models;

namespace Student.Controllers
{
    public class LoginController : Controller
    {
        public IActionResult SignIn()
        {
            return View();
        }



        [HttpPost]
        public IActionResult SignIn(User u)
        {
            if(ModelState.IsValid)
            {
                if(u.UserName == "messi" &&
                   u.Password == "messi10")
                {
                    HttpContext.Session.SetString("UserName", u.UserName);
                    return Redirect("/Home/Index");
                }

               
            }

            return View(u);
        }



        public IActionResult SignOut()
        {
            HttpContext.Session.Remove("UserName");

            return Redirect("/Login/SignIn");
        }
    }
}
