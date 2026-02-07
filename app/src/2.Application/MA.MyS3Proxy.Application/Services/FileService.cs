using System.Collections.Generic;
using System.Threading.Tasks;
using MA.MyS3Proxy.Application.Interfaces;

namespace MA.MyS3Proxy.Application.Services;

public class FileService : IFileService
{
    public Task<string> GetFile(string folder, string fileName) => Task.FromResult("cotacao.txt");
    public Task<List<string>> ListAllFilesInFolder(string folder) => Task.FromResult(new List<string> {"cotacao1.txt", "cotacao2.txt"});
}
