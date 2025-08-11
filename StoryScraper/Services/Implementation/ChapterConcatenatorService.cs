using StoryScraper.Services.Interface;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StoryScraper.Services.Implementation
{
    public class ChapterConcatenatorService : IChapterConcatenatorService
    {
        public Task<string> ConcatChaptersAsync(List<string> chapterTexts)
        {
            var concatenated = new StringBuilder();

            for (int i = 0; i < chapterTexts.Count; i++)
            {
                string chapter = chapterTexts[i];
                string cleanedChapter = CleanChapter(chapter);

                concatenated.Append(cleanedChapter);

                if (i < chapterTexts.Count - 1)
                {
                    concatenated.AppendLine("\n---------------------");
                }
            }

            return Task.FromResult(concatenated.ToString());
        }

        private string CleanChapter(string chapter)
        {
            var lines = chapter.Split(new[] { "\r\n", "\r", "\n" }, StringSplitOptions.None);
            var cleanedLines = new List<string>();

            bool headerSkipped = false;
            int headerLines = 2; 

            for (int j = 0; j < lines.Length; j++)
            {
                if (!headerSkipped && j < headerLines)
                {
                    // Skip the "--- Chương X ---" and "Chương X: Title" lines
                    continue;
                }
                headerSkipped = true;
                cleanedLines.Add(lines[j].Trim());
            }

            return string.Join(Environment.NewLine, cleanedLines).Trim();
        }
    }
}
