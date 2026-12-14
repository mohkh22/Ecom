using Ecom.Core.Services;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;

namespace Ecom.Infrastructure.Repositories.Services
{
    public class ImageManagementService : IImageManagementService
    {
        private readonly IWebHostEnvironment _webHostEnvironment;

        public ImageManagementService(IWebHostEnvironment webHostEnvironment)
        {
            _webHostEnvironment = webHostEnvironment;
        }

        public async Task<List<string>> AddImageAsync(IFormFileCollection formFiles, string src)
        {
             List<string> saveImageSrc = new List<string>();

            string ImageDirectory = Path.Combine("wwwroot", "Images", src);

            if(Directory.Exists(ImageDirectory) is not true)
            {
                Directory.CreateDirectory(ImageDirectory); 
            }

            foreach(var item in formFiles)
            {
                if(item.Length > 0)
                {
                    string ImageName = Guid.NewGuid().ToString() + Path.GetExtension(item.FileName); 

                    string ImagePath = Path.Combine(ImageDirectory, ImageName);

                    using(FileStream stream = new FileStream(ImagePath, FileMode.Create))
                    {
                        await item.CopyToAsync(stream); 

                    }

                    saveImageSrc.Add($"/Images/{src}/{ImageName}");
                }
            }

            return saveImageSrc; 
        }

        public void DeleteImageAsync(string imageUrl)
        {
            imageUrl = imageUrl.TrimStart('/'); 
            var url = Path.Combine(_webHostEnvironment.WebRootPath, imageUrl); 
           if(File.Exists(url))
            {
                File.Delete(url);
            }
           
        }
    }
}
