using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StoryScraper.Services.Interface
{
    public interface IAudioRenamerService
    {
        Task<(bool IsSuccess, string LogMessage)> RenameFilesAsync(List<string> filePaths, string namePrefix, int startIndex);
    }
}
