using ActorsManagement.Filters;
using ActorsManagement.Models;
using Microsoft.AspNetCore.Mvc;

namespace ActorsManagement.Controllers
{
    public class HomeController : Controller
    {
        ActorDAL aObject = new ActorDAL();


        [AuthFilter]
        public IActionResult Index()
        {
            List<Artist> artists = aObject.GetAllArtists();
            return View(artists);
        }



        [AuthFilter]
        public IActionResult Create()
        {
            return View();
        }


        [AuthFilter]
        [HttpPost]
        public IActionResult Create(Artist artist)
        {
            if (ModelState.IsValid)
            {
                int rowsAffected =aObject.AddArtist(artist);
                return Redirect("/Home/Index");
            }

            return View(artist);
        }




        [AuthFilter]
        public IActionResult Edit(int id)
        {
            Artist artist = aObject.GetArtist(id);
            return View(artist);
        }


        [AuthFilter]
        [HttpPost]
        public IActionResult Edit(Artist u)
        {
            if (ModelState.IsValid)
            {
                int rowsAffected = aObject.UpdateArtist(u);
                return Redirect("/Home/Index");
            }

            return View(u);
        }


        [AuthFilter]
        public IActionResult Delete(int id)
        {
            aObject.DeleteArtist(id);
            return Redirect("/Home/Index");
        }

    }
}
