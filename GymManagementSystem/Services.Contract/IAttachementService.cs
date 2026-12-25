namespace GymManagementSystemOnline.Services.Contract
{
    public interface IAttachementService
    {
        //Upload
        Task<string?> UploadAsync(Stream fileStream, string fileName, string folderName, CancellationToken ct = default);
        //Delete
        bool Delete(string fileName, string folderName);

        //Get File
        (Stream stream, string contentType)? GetFile(string fileName, string folderName);
    }
}
