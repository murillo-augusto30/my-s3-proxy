using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace MA.MyS3Proxy.Api.Controllers
{
    [Route("api/files")]
    [ApiController]
    public class FileController : ControllerBase
    {
        [HttpGet("{folder}/{fileName}")]
        public IActionResult Get(string folder, string fileName) => Ok($"File recovered: {fileName} in folder: {folder}");

        [HttpGet("{folder}")]
        public IActionResult Get(string folder) => Ok($"No file sent. Listing all files in folder: {folder}");
    }
}
