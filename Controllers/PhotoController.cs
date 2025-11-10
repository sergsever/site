using Microsoft.AspNetCore.Mvc;
using site.Models;
using site.services;

namespace site.Controllers
{
    public class PhotoController : Controller
    {
        private readonly PhotoService photoService;
        public PhotoController(PhotoService photoService) {
            this.photoService = photoService;
        }
        public IActionResult Index()
        {
            PhotosModel model = new PhotosModel();
            model.Photos = photoService.GetPhotos();
            return View(model);
        }

        public IActionResult Show(string fileName)
        {
            var model = new ShowModel { FileName = fileName };
            return View(model);
        }
    }
}
