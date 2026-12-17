using PortfolioManagement.DTOs;
using PortfolioManagement.Helpers;

namespace PortfolioManagement.Services
{
    /// <summary>
    /// Daily file upload - same as the old PortfolioFileUpload.aspx:
    /// saves the chosen file on the trade share under the fixed name for the date,
    /// and refuses when a file for that date is already there.
    /// </summary>
    public class FileUploadService
    {
        private readonly TradeFileStore _files;

        public FileUploadService(TradeFileStore files)
        {
            _files = files;
        }

        public List<FileUploadStatusDto> GetStatus(DateTime date)
        {
            return _files.UseShare(() =>
                TradeFileStore.Types.Select(t => new FileUploadStatusDto
                {
                    FILE_TYPE = t.Key,
                    CAPTION = t.Value.Caption,
                    EXT = t.Value.Ext,
                    FILE_NAME = _files.GetFileName(t.Key, date),
                    FILE_EXISTS = File.Exists(_files.GetPath(t.Key, date))
                }).ToList());
        }

        public async Task<string> SaveAsync(DateTime date, string fileType, IFormFile file)
        {
            if (!TradeFileStore.Types.TryGetValue(fileType ?? "", out var type))
                throw new Exception("Unknown file type");
            if (file == null || file.Length == 0)
                throw new Exception("Please select a file to upload.");

            var ext = Path.GetExtension(file.FileName);
            if (!string.Equals(ext, type.Ext, StringComparison.OrdinalIgnoreCase))
                throw new Exception($"{type.Caption} must be a {type.Ext} file.");

            var path = _files.GetPath(fileType!, date);

            await _files.UseShareAsync(async () =>
            {
                var folder = Path.GetDirectoryName(path)!;
                if (!Directory.Exists(folder))
                    throw new Exception($"Folder not found on the share: {folder}");
                if (File.Exists(path))
                    throw new Exception("Upload failed: file already saved on that date.");

                // FileMode.CreateNew: never overwrite an existing file
                await using var stream = new FileStream(path, FileMode.CreateNew, FileAccess.Write);
                await file.CopyToAsync(stream);
                return true;
            });

            return Path.GetFileName(path);
        }
    }
}
