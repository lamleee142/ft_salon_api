using Core.Domain.Types.Storage;

namespace Core.Application.RequestClients.Storage
{
    public interface IStorageRequestClient : IService
    {
        Task<FileUploadResponse> UploadFile(IFormFile file);

        Task<FileUploadResponse> UploadFileWithOutToken(IFormFile file);
    }
}
