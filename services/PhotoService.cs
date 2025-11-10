using System.IO;
using System.Runtime.InteropServices;
using System.Runtime.Serialization.Formatters;

namespace site.services
{    public class PhotoService
    {
        private readonly IConfiguration _configuration;
        protected string PhotoDir { get; set; }
        public PhotoService(IConfiguration configuration)
        {
            var os = System.Runtime.InteropServices.RuntimeInformation.IsOSPlatform(OSPlatform.Windows);
            _configuration = configuration;
            if (os)
            {
                PhotoDir = @_configuration["WindowsPhotodir"] ?? "..\\photo";
            }
            else
            {
                PhotoDir = _configuration["LinuxPhotodir"] ?? "../photo";
            }
        }

        public PhotoService()
        {
        }

        public List<string> GetPhotos()
        {
            var photos = new List<string>();
            foreach(var file in Directory.EnumerateFiles(PhotoDir))
            {
                photos.Add(Path.GetFileName(file));
            }
            return photos;
        }
    }
}
