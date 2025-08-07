using StoryScraper.Services.Interface;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StoryScraper.Services.Implementation
{
    public class AudioRenamerService : IAudioRenamerService
    {
        public async Task<(bool IsSuccess, string LogMessage)> RenameFilesAsync(List<string> filePaths, string namePrefix, int startIndex)
        {
            var log = new List<string>();
            bool isSuccess = true;

            if (filePaths == null || filePaths.Count == 0)
            {
                return (false, "No files provided to rename.");
            }

            if (string.IsNullOrWhiteSpace(namePrefix))
            {
                return (false, "Name prefix cannot be empty.");
            }

            if (startIndex < 1)
            {
                return (false, "Start index must be a positive number.");
            }

            for (int i = 0; i < filePaths.Count; i++)
            {
                string filePath = filePaths[i];
                try
                {
                    if (!File.Exists(filePath))
                    {
                        log.Add($"File not found: {filePath}");
                        isSuccess = false;
                        continue;
                    }

                    string directory = Path.GetDirectoryName(filePath) ?? string.Empty;
                    string extension = Path.GetExtension(filePath);
                    string newFileName = $"{namePrefix}{startIndex + i}{extension}";
                    string newFilePath = Path.Combine(directory, newFileName);

                    // Handle duplicate filenames
                    int suffix = 1;
                    while (File.Exists(newFilePath))
                    {
                        newFileName = $"{namePrefix}{startIndex + i}_{suffix}{extension}";
                        newFilePath = Path.Combine(directory, newFileName);
                        suffix++;
                    }

                    await Task.Run(() => File.Move(filePath, newFilePath));
                    log.Add($"Renamed '{filePath}' to '{newFileName}'");
                }
                catch (Exception ex)
                {
                    log.Add($"Error renaming '{filePath}': {ex.Message}");
                    isSuccess = false;
                }
            }

            return (isSuccess, string.Join("\n", log));
        }
    }
}
