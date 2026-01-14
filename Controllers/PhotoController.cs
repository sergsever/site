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
        public async Task<IActionResult> IndexAsync()
        {
            PhotosModel model = new PhotosModel();
            model.Photos = await photoService.GetPhotos();
            return View(model);
        }

        public async Task<IActionResult> Show(string fileName)
        {
            var model = new ShowModel { FileName = fileName };
            return await Task.Run(() => View(model));
        }
    }
}
