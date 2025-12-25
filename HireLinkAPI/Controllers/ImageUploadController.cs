
using CloudinaryDotNet;

namespace HireLinkAPI.Controllers
{
    [Route("api/images")]
    public class ImageUploadController : Controller
    {
        private readonly CloudinaryService _cloudinaryService;

        public ImageUploadController(CloudinaryService cloudinaryService)
        {
            _cloudinaryService = cloudinaryService;
        }

        [HttpPost("upload")]
        [Consumes("multipart/form-data")] // This tells Swagger to handle file uploads
        public async Task<IActionResult> UploadImage(IFormFile file)
        {
            if (file == null || file.Length == 0)
            {
                return BadRequest("No file uploaded.");
            }
            Console.WriteLine("before upload");
            var imageUrl = await _cloudinaryService.UploadImageAsync(file);
            return Ok(new { imageUrl });
        }
    }
}

