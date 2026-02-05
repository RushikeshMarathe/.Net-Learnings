using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Student.Filters;
using Student.Models;

namespace Student.Controllers
{
    
    public class HomeController : Controller
    {

        ArtistDAL artistDAL = new ArtistDAL();

        [AuthFilter]
        public IActionResult Index()
        {
            List<Artist> myList = artistDAL.Getartists();


            return View(myList);
        }

        [AuthFilter]
        public IActionResult Create()
        {
            return View();
        }

        [AuthFilter]
        [HttpPost]
        public IActionResult Create(Artist art)
        {

            if (ModelState.IsValid)
            {
                int rowaffct = artistDAL.AddArtist(art);
                return Redirect("/Home/Index");
            }

            return View(art);


        }

        [AuthFilter]
        public IActionResult Edit(int id)
        {

            Artist art = artistDAL.GetArtist(id);

            return View(art);
        }

        [AuthFilter]
        [HttpPost]
        public IActionResult Edit(Artist art)
        {

            if (ModelState.IsValid)
            {
                int rowaffct = artistDAL.UpdateArtist(art);
                return Redirect("/Home/Index");
            }

            return View(art);


        }

        [AuthFilter]
        public IActionResult Delete(int id)
        {

            int row = artistDAL.deleteArtist(id);

            return Redirect("/Home/Index");

        }


    }
}
