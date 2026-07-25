using CrewTraining.Infrastructure.AI.DTOs;
using UglyToad.PdfPig;
using UglyToad.PdfPig.Content;

namespace CrewTraining.Infrastructure.DocumentProcessing;

public class PdfParserService
{
    public List<PdfModuleData> ParsePdf(string filePath)
    {
        var modules = new List<PdfModuleData>();
        PdfModuleData? currentModule = null;

        using var pdf = PdfDocument.Open(filePath);

        foreach (var page in pdf.GetPages())
        {
            var words = page.GetWords()
                .OrderBy(w => w.BoundingBox.Bottom) // Сортируем сверху вниз
                .ThenBy(w => w.BoundingBox.Left)    // Затем слева направо
                .ToList();

            if (words.Count == 0) continue;

            // Группируем слова в строки по Y-координате
            var lines = GroupWordsIntoLines(words);
            
            // Анализируем строки
            for (int i = 0; i < lines.Count; i++)
            {
                var line = lines[i];
                
                // Определяем: это заголовок или фраза
                if (IsTitle(line))
                {
                    // Сохраняем предыдущий модуль
                    if (currentModule != null)
                        modules.Add(currentModule);

                    currentModule = new PdfModuleData
                    {
                        Title = line,
                        TitleEn = ExtractEnglishTitle(lines, ref i)
                    };
                }
                else if (currentModule != null && IsPhraseLine(line))
                {
                    var ruPhrase = line;
                    var enPhrase = FindCorrespondingEnglish(lines, i);
                    
                    currentModule.Phrases.Add(new PhrasePair
                    {
                        Russian = ruPhrase,
                        English = enPhrase,
                        Context = ExtractContext(lines, i)
                    });
                }
            }
        }

        // Сохраняем последний модуль
        if (currentModule != null)
            modules.Add(currentModule);

        return modules;
    }

    private List<string> GroupWordsIntoLines(List<Word> words)
    {
        var lines = new List<string>();
        const double yTolerance = 5; // Допуск по Y для группировки в строку

        var grouped = words
            .GroupBy(w => Math.Round(w.BoundingBox.Bottom / yTolerance) * yTolerance)
            .OrderBy(g => g.Key);

        foreach (var group in grouped)
        {
            var lineWords = group.OrderBy(w => w.BoundingBox.Left);
            lines.Add(string.Join(" ", lineWords.Select(w => w.Text)));
        }

        return lines;
    }

    private bool IsTitle(string line)
    {
        // Заголовки обычно короткие и могут содержать заглавные буквы
        return line.Length < 150 && 
               (line.Any(char.IsUpper) || line.Contains("boarding") || line.Contains("Passenger"));
    }

    private bool IsPhraseLine(string line)
    {
        // Фразы длиннее заголовков
        return line.Length > 10;
    }

    private string ExtractEnglishTitle(List<string> lines, ref int currentIndex)
    {
        // Английский заголовок обычно в скобках на следующей строке
        if (currentIndex + 1 < lines.Count)
        {
            var nextLine = lines[currentIndex + 1];
            if (nextLine.StartsWith("(") && nextLine.EndsWith(")"))
            {
                currentIndex++;
                return nextLine.Trim('(', ')');
            }
        }
        return string.Empty;
    }

    private string FindCorrespondingEnglish(List<string> lines, int ruIndex)
    {
        // Английская фраза идет после русской (или через одну строку)
        if (ruIndex + 1 < lines.Count)
            return lines[ruIndex + 1];
        return string.Empty;
    }

    private string? ExtractContext(List<string> lines, int currentIndex)
    {
        // Контекст - короткая строка перед фразой (например "Особо важные пассажиры")
        if (currentIndex > 0 && lines[currentIndex - 1].Length < 50)
            return lines[currentIndex - 1];
        return null;
    }
}