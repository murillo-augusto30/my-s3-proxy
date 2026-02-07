using System.Collections.Generic;

namespace MA.MyS3Proxy.Application.Interfaces;

public interface IFileService
{
    public Task<string> GetFile(string folder, string fileName);
    public Task<List<string>> ListAllFilesInFolder(string folder);
}
