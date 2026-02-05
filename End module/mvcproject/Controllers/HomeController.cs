using Microsoft.AspNetCore.Mvc;
using mvcproject.Models;
using System.Diagnostics;

namespace mvcproject.Controllers
{
    public class HomeController : Controller
    {
      
        EmpDAL empobj=new EmpDAL();
        public IActionResult Index()
        {
            List<Employee> emps=empobj.getAllemp();

            return View("index" , emps);
        }

        
      
    }
}
