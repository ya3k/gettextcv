using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StoryScraper.Models
{
    public class ScrapeResult
    {
        public string Content { get; set; } = string.Empty;
        public string LogMessage { get; set; } = string.Empty;
        public bool IsSuccess { get; set; }
    }
}
