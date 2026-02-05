using System.Diagnostics;
using EmployeeManagement.Models;
using Microsoft.AspNetCore.Mvc;

namespace EmployeeManagement.Controllers
{
    public class HomeController : Controller
    {

        public IActionResult Index()
        {
            EmpDAL eObject = new EmpDAL();
            List<Employee> emps = eObject.getEmps();
            return View(emps);
        }


      

    }
}
