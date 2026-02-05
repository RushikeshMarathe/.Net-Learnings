using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using MVCDemo.Filters;
using MVCDemo.Models;

namespace MVCDemo.Controllers
{
    [LogFilter]
    public class HomeController : Controller
    {

        StudentViewModel svm = new StudentViewModel();


        [AuthFilter]
        public IActionResult Index()
        {
            ViewBag.Title = "Home";
            ViewBag.UserName = GetuserName();


            List<Student> students = svm.GetStudents();

            return View(students);
        
        }

        public IActionResult About()
        {
            ViewBag.Title = "About Us";
            ViewBag.UserName = GetuserName();
            return View();
        }

        public IActionResult Contact()
        {
            ViewBag.Title = "Contact Us";
            ViewBag.UserName = GetuserName();
            return View();
        }

        private string GetuserName()
        {
            if (HttpContext.Session.GetString("UserName") != null ||
                HttpContext.Session.GetString("UserName") != "")
            {
                return HttpContext.Session.GetString("UserName");
            }

            return "Guest";
        }

        [AuthFilter]
        public IActionResult Create()
        {

            return View();
        }


        [AuthFilter]
        [HttpPost]
        public IActionResult Create(Student student)
        {
            if(ModelState.IsValid)
            {
                svm.AddStudent(student);
                return Redirect("/Home/Index");
            }
            else
            {
                ViewBag.Message = "something is not right with data!";
                return View(student);
            }   
        }



        public IActionResult Edit(int id)
        {
            Student student = svm.GetStudent(id);
            return View(student);
        }


        [AuthFilter]
        [HttpPost]
        public IActionResult Edit(Student updatedStudent)
        {
            if (ModelState.IsValid)
            {
               int rowsAffected =  svm.UpdateStudent(updatedStudent);
                if (rowsAffected > 0)
                {
                    return Redirect("/Home/Index");
                }
                else
                {
                    ViewBag.Message = "Failed to update record!";
                    return View(updatedStudent);
                }
                    
            }
            else
            {
                ViewBag.Message = "something is not right with data!";
                return View(updatedStudent);
            }



        }







        [AuthFilter]
        public IActionResult Delete(int id)
        {
            svm.RemoveStudent(id);
            return Redirect("/Home/Index");

        }
    }
}
