using Arenio.Application.Settings;
using Arenio.Persistence.Abstracts;
using Microsoft.Extensions.Options;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Extensions.Options;
using Microsoft.AspNetCore.Http;
using SixLabors.ImageSharp.Formats.Webp;
using SixLabors.ImageSharp;
using SixLabors.ImageSharp.Formats.Webp;
using SixLabors.ImageSharp.Formats;
using SixLabors.ImageSharp.Processing;
namespace Arenio.Persistence.Services
{
    public  class FileService:IFileService
    {
        

    private readonly StorageSettings _storageSettings;
    private readonly IImageValidator _validator;

    public FileService(
        IImageValidator validator,
        IOptions<StorageSettings> storageSettings)
    {
        _validator = validator;
        _storageSettings = storageSettings.Value;
    }
       
        public async Task<List<string>> UploadAsync(List<IFormFile> files)
        {

           
            var result = new List<string>();

            var root = Path.Combine(
                Directory.GetCurrentDirectory(),
                _storageSettings.RootPath,
                _storageSettings.StadiumFolder);

            if (!Directory.Exists(root))
                Directory.CreateDirectory(root);

            foreach (var file in files)
            {
                await _validator.ValidateAsync(file);

                var fileName = $"{Guid.NewGuid()}.webp";

                var fullPath = Path.Combine(root, fileName);

                await SaveAsWebp(file, fullPath);

                result.Add(
                    $"{_storageSettings.StadiumFolder}/{fileName}");
            }

            return result;
        }
        private static async Task SaveAsWebp(
    IFormFile file,
    string path)
        {
            using var stream = file.OpenReadStream();

            var options = new DecoderOptions
            {
                MaxFrames = 1
            };

            using var image = await Image.LoadAsync(options, stream);

            image.Metadata.ExifProfile = null;

            image.Mutate(x =>
            {
                x.Resize(new ResizeOptions
                {
                    Mode = ResizeMode.Max,
                    Size = new Size(1920, 1920)
                });
            });

            await image.SaveAsync(path, new WebpEncoder
            {
                Quality = 80
            });
        }
        public Task DeleteAsync(string relativePath)
        {
            if (string.IsNullOrWhiteSpace(relativePath))
                return Task.CompletedTask;

            var fullPath = Path.Combine(
                Directory.GetCurrentDirectory(),
                _storageSettings.RootPath,
                relativePath);

            if (File.Exists(fullPath))
            {
                File.Delete(fullPath);
            }

            return Task.CompletedTask;
        }



    }
}
