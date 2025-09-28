using Microsoft.AspNetCore.Http;

namespace KvizWebServer.Interfaces
{
    public interface IFileStorageService
    {
        string SaveFile(IFormFile file, string folder = "uploads");

        void DeleteFile(string fileName, string folder = "uploads");
    }
}
