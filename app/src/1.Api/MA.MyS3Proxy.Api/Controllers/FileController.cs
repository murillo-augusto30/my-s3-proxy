using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using MA.MyS3Proxy.Application.Interfaces;

namespace MA.MyS3Proxy.Api.Controllers
{
    [Route("api/files")]
    [ApiController]
    public class FileController : ControllerBase
    {
        IFileService _fileService;
        FileController(IFileService fileService)
        {
            _fileService = fileService;
        }

        [HttpGet("{folder}/{fileName}")]
        public IActionResult GetFONFON(string folder, string fileName) => Ok($"File recovered: {fileName} in folder: {folder}");

        [HttpGet("{folder}")]
        public IActionResult GetEOQ(string folder) => Ok($"No file sent. Listing all files in folder: {folder}");

    }
}
