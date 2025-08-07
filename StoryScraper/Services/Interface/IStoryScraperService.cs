using StoryScraper.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StoryScraper.Services.Interface
{
    public interface IStoryScraperService
    {
        Task<ScrapeResult> ScrapeChaptersRangeAsync(string urlBase, int startChapter, int endChapter, Action<string> logCallback);
    }
}
