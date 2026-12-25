using GymManagementSystemOnline.Services.Contract;

namespace GymManagementSystemOnline.Services
{
    public class AttachementService : IAttachementService
    {
        // Max allowed Size [5mb] => 5*1024*1024  convert it into bytes
        private const long MaxFileSize = 5 * 1024 * 1024;

        //Allowed  Extensions
        private static readonly string[] AllowedExtensions = [".jpg", ".png", ".jpeg"];
        private readonly ILogger<AttachementService> _logger;
        private readonly IWebHostEnvironment _env;

        public AttachementService(ILogger<AttachementService> logger,IWebHostEnvironment env)
        {
            _logger = logger;
            _env = env;
        }



        public async Task<string?> UploadAsync(Stream fileStream, string fileName, string folderName, CancellationToken ct = default)
        {
            //Stream:Pipeline that make a streaming with server [file cut it into chunks or bytes] byte by byte till it uploaded completely


            //1)validate uploaded file on input stream [exists,readable 1),not empty,not greater than max size]

            if (fileStream is null || !fileStream.CanRead)
                return null!;

            //2)
            if(fileStream.Length>MaxFileSize)
            {
                _logger.LogWarning($"Rejected Upload bec file too large:{fileStream.Length}");
                return null!;
            }


            //3) Validate Extension

            var extension = Path.GetExtension(fileName).ToLowerInvariant();  // .

            if(string.IsNullOrEmpty(extension)||!AllowedExtensions.Contains(extension))
            {
                _logger.LogWarning($"Rejected Upload bec file extension is invalid:{extension}");

                return null!;
                
            }


            //4) Locate Folder

            var folderFullPath = Path.Combine(_env.ContentRootPath,folderName);

            Directory.CreateDirectory(folderFullPath);



            //5)Generate Unique File Name

            var storedFileName = $"{Guid.NewGuid()}{extension}";



            //6) folderFullPath+fileName

            var filePath = Path.Combine(folderFullPath, storedFileName);



            //7) Save File on server [By open destenation stream and copy bytes of source stream into it]

            try
            {
                await using var fs = new FileStream(filePath, FileMode.CreateNew, FileAccess.Write, FileShare.None);
                //File Mode: determine how file physically opened or created
                //1)Create new: Create new File ,throw ex if already exist
                //2)Create : Create new file if not exist , Override existed filepath 
                //3)open:Open existing file ,throw ex if not exist
                //4) openOrCreate:Open existing file,If not exist will Create it then open
                //5)Truncate : open exisiting file ,clear content of this bytes Length =0
                //6)Append :Open exisitng file , Append bytes at end of the file 

                //FileAccess: our app access to this file 
                //1)Read :Allow reading bytes from file only
                //2) write :Allow writing to file only
                //3)ReadWrite :Allow Reading and writing


                //FileShare :Control Other Processes access to this file [external Threads or apps]
                //None : Prevent any other process except main proccess to do anything with file
                //Read : Allow other proccesses to read from file
                //Wite : Allow other proccesses to write into file

                await fileStream.CopyToAsync(fs, ct);


                return storedFileName;


            }
            catch (Exception)
            {
                _logger.LogError($"Failed to Upload file:{storedFileName}");
                return null!;
            }




        }

        public bool Delete(string fileName, string folderName)
        {
            if (string.IsNullOrEmpty(fileName) || string.IsNullOrEmpty(folderName))
                return false;

            try
            {
                var folderFullPath = Path.Combine(_env.ContentRootPath, folderName);
                var filePath = Path.Combine(folderFullPath, Path.GetFileName(fileName));  // clean up file Name

                if (!File.Exists(filePath))
                    return false;

                File.Delete(filePath);

                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed To delete Photo from server");
                return false;
            }
        }

        public (Stream stream, string contentType)? GetFile(string fileName, string folderName)
        {
            if (string.IsNullOrEmpty(fileName) || string.IsNullOrEmpty(folderName))
                return null;

            var folderFullPath = Path.Combine(_env.ContentRootPath, folderName);
            var filePath = Path.Combine(folderFullPath, Path.GetFileName(fileName));  // clean up file Name

            if (!File.Exists(filePath))
                return null;

            var extension = Path.GetExtension(fileName).ToLowerInvariant();

            var contentType = extension switch
            {
                ".jpg" or ".jpeg" => "image/jpeg",
                ".png" => "image/png",
                _ => "application/octet-stream"   // unknow binary file [not from allowed extensions]
            };

            var stream = new FileStream(filePath, FileMode.Open, FileAccess.Read, FileShare.Read);



            return (stream, contentType);



        }
    }
}
