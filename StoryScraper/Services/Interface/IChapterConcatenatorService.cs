using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StoryScraper.Services.Interface
{
    public interface IChapterConcatenatorService
    {
        Task<string> ConcatChaptersAsync(List<string> chapterTexts);
    }
}
