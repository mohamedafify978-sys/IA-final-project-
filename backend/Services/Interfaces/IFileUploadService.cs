namespace Eventra.Services.Interfaces
{
    public interface IFileUploadService
    {
        Task<string> UploadAsync(IFormFile file, string folder);
        Task DeleteAsync(string fileUrl);
    }
}
