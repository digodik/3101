using System;
using System.IO;
using System.Text;

class Program
{
    static async Task Main()
    {
        Console.OutputEncoding = Encoding.UTF8;

        //Console.WriteLine("Введіть шлях до вхідної теки: ");
        //string inputDir = Console.ReadLine() ?? "";

        //Console.WriteLine("Введіть шлях до вихідної теки: ");
        //string outputDir = Console.ReadLine() ?? ""; 

        //if (!Directory.Exists(inputDir))
        //{
        //    Console.WriteLine("Вхідна тека не існує.");
        //    return;
        //}

        string projectDir = Directory.GetParent(Directory.GetCurrentDirectory())!.Parent!.Parent!.FullName;

        Console.Write("Введіть назву вхідної теки: ");
        string inputFolderName = Console.ReadLine() ?? "";

        Console.Write("Введіть назву вихідної теки: ");
        string outputFolderName = Console.ReadLine() ?? "";

        string inputDir = Path.Combine(projectDir, inputFolderName);
        string outputDir = Path.Combine(projectDir, outputFolderName);

        if (!Directory.Exists(inputDir))
        {
            Console.WriteLine("Вхідна тека не існує.");
            return;
        }

        Directory.CreateDirectory(inputDir);
        Directory.CreateDirectory(outputDir);

        Console.WriteLine($"\nВхідна тека: {inputDir}");
        Console.WriteLine($"Вихідна тека: {outputDir}\n");

        int maxMb = 10485760;
        string[] txtFiles = Directory.GetFiles(inputDir, "*.txt", SearchOption.AllDirectories);

        Console.WriteLine($"\nЗнайдено {txtFiles.Length} .txt файлів:\n");

        var reportLines = new List<string>();


        foreach (var srcFilePath in txtFiles)
        {
            FileInfo fileInfo = new FileInfo(srcFilePath);
            string shortlyPath = Path.Combine(inputFolderName, Path.GetRelativePath(inputDir, srcFilePath));

            if (fileInfo.Length > maxMb)
            {
                Console.WriteLine($"Пропущено: {shortlyPath} \nТекстовий файл має бути менше 10мб\n");
                continue;
            }

            Console.WriteLine($"Обробка: {shortlyPath}");
            string relativePath = Path.GetRelativePath(inputDir, srcFilePath);
            string dstFilePath = Path.Combine(outputDir, relativePath);
            Directory.CreateDirectory(Path.GetDirectoryName(dstFilePath)!);

            int countOflines = 0;
            int spacesRemoved = 0;

            using (var r = new StreamReader(srcFilePath, new UTF8Encoding(false), detectEncodingFromByteOrderMarks: true))
            using (var w = new StreamWriter(dstFilePath, false, new UTF8Encoding(false)))
            {
                string? line;
                while ((line = await r.ReadLineAsync()) != null)
                {
                    countOflines++;
                    int oldLength = line.Length;

                    line = line.TrimEnd();
                    spacesRemoved += oldLength - line.Length;
                    await w.WriteLineAsync($"{line}\n");
                }
            }

            Console.WriteLine($"Завершено: {relativePath} | \nКількість рядків: {countOflines},\nВидалено пробілів: {spacesRemoved}\n");

            reportLines.Add($"Шлях: {relativePath};\nКількість рядків: {countOflines};\nВидалено пробілів: {spacesRemoved}.\n");

        }

        string reportPath = Path.Combine(outputDir, "report.csv");
        await File.WriteAllLinesAsync(reportPath, reportLines, Encoding.UTF8);
        string shortReportPath = Path.GetRelativePath(projectDir, reportPath);
        Console.WriteLine($"\nЗвіт збережено: {shortReportPath}");

    }
}
