using System.CommandLine;

// הגדרת RootCommand
var rootCommand = new RootCommand("CLI לאריזת קוד - מאחד קבצי מקור לקובץ אחד");

#region Options Definition

var languageOption = new Option<string>(
    new[] { "--language", "-l" },
    "שפת הקוד (למשל cs, py) או 'all' לכל סוגי הקבצים הנתמכים") 
    { IsRequired = true };

var outputOption = new Option<string>(
    new[] { "--output", "-o" },
    "שם קובץ היעד (bundle) שיווצר") 
    { IsRequired = true };

var noteOption = new Option<bool>(
    new[] { "--note", "-n" },
    "האם להוסיף הערה עם נתיב הקובץ המקורי לפני התוכן שלו");

var removeEmptyLinesOption = new Option<bool>(
    new[] { "--remove-empty-lines", "-r" },
    "האם למחוק שורות ריקות מקבצי המקור");

var authorOption = new Option<string>(
    new[] { "--author", "-a" },
    "שם היוצר שיופיע בראש הקובץ המאוחד");

var sortOption = new Option<string>(
    new[] { "--sort", "-s" },
    () => "name",
    "סדר הקבצים בקובץ: 'name' (לפי שם) או 'type' (לפי סיומת)");

#endregion

#region Bundle Command

var bundleCommand = new Command("bundle", "מאחד קבצי קוד לקובץ אחד לפי הגדרות");
bundleCommand.AddOption(languageOption);
bundleCommand.AddOption(outputOption);
bundleCommand.AddOption(noteOption);
bundleCommand.AddOption(removeEmptyLinesOption);
bundleCommand.AddOption(authorOption);
bundleCommand.AddOption(sortOption);

bundleCommand.SetHandler((string language, string output, bool note, bool removeEmptyLines, string author, string sort) =>
{
    var currentDirectory = Directory.GetCurrentDirectory();
    string[] excludedFolders = { "bin", "obj", "debug", ".git" };

    var matchingFiles = FileProcessor.GetMatchingFiles(currentDirectory, language, excludedFolders, sort);

    try
    {
        using var writer = new StreamWriter(output);
        
        if (!string.IsNullOrWhiteSpace(author))
        {
            writer.WriteLine($"// Author: {author}");
            writer.WriteLine();
        }

        foreach (var file in matchingFiles)
        {
            if (note)
            {
                writer.WriteLine($"// File: {Path.GetRelativePath(currentDirectory, file)}");
            }

            var lines = File.ReadAllLines(file);
            foreach (var line in lines)
            {
                if (removeEmptyLines && string.IsNullOrWhiteSpace(line)) continue;
                writer.WriteLine(line);
            }
            writer.WriteLine(); // רווח בין קבצים
        }
        Console.WriteLine($"✅ הצלחה! נוצר קובץ bundle בנתיב: {output}");
    }
    catch (Exception ex)
    {
        Console.WriteLine($"❌ שגיאה בכתיבת הקובץ: {ex.Message}");
    }

}, languageOption, outputOption, noteOption, removeEmptyLinesOption, authorOption, sortOption);

#endregion

#region Create-Rsp Command

var createRspCommand = new Command("create-rsp", "עוזר אינטראקטיבי ליצירת קובץ תגובה (Response File)");

createRspCommand.SetHandler(async () =>
{
    Console.Write("📌 שפה (cs, py, js... או all): ");
    string language = Console.ReadLine() ?? "all";

    Console.Write("📁 שם קובץ פלט: ");
    string output = Console.ReadLine() ?? "bundle.txt";

    Console.Write("📌 להוסיף הערת מקור? (y/n): ");
    bool note = Console.ReadLine()?.Trim().ToLower() == "y";

    Console.Write("🧹 למחוק שורות ריקות? (y/n): ");
    bool removeEmpty = Console.ReadLine()?.Trim().ToLower() == "y";

    Console.Write("✍️ שם מחבר (אופציונלי): ");
    string author = Console.ReadLine() ?? "";

    List<string> parts = new() { "bundle", $"-l {language}", $"-o \"{output}\"" };
    if (note) parts.Add("-n");
    if (removeEmpty) parts.Add("-r");
    if (!string.IsNullOrWhiteSpace(author)) parts.Add($"-a \"{author}\"");

    string fullCommand = string.Join(" ", parts);
    Console.Write("📄 שם קובץ ה-rsp לשמירה (למשל myconfig.rsp): ");
    string rspFile = Console.ReadLine() ?? "command.rsp";

    try
    {
        await File.WriteAllTextAsync(rspFile, fullCommand);
        Console.WriteLine($"✅ קובץ ה-Response נשמר בהצלחה: {rspFile}");
        Console.WriteLine($"ניתן להריץ אותו בעזרת: @{rspFile}");
    }
    catch (Exception ex)
    {
        Console.WriteLine($"❌ שגיאה בשמירת הקובץ: {ex.Message}");
    }
});

#endregion

rootCommand.AddCommand(bundleCommand);
rootCommand.AddCommand(createRspCommand);

await rootCommand.InvokeAsync(args);

// לוגיקת עיבוד הקבצים
public static class FileProcessor
{
    public static List<string> GetMatchingFiles(string directory, string language, string[] excludedFolders, string sort = "name")
    {
        var allFiles = Directory.GetFiles(directory, "*.*", SearchOption.AllDirectories)
            .Where(file => 
            {
                string relativePath = Path.GetRelativePath(directory, file);
                return !excludedFolders.Any(folder => 
                    relativePath.Split(Path.DirectorySeparatorChar).Contains(folder));
            });

        IEnumerable<string> filtered;
        if (language.ToLower() == "all")
        {
            string[] codeExtensions = { ".cs", ".js", ".ts", ".py", ".java", ".cpp", ".c", ".html", ".css" };
            filtered = allFiles.Where(file => codeExtensions.Contains(Path.GetExtension(file).ToLower()));
        }
        else
        {
            string extension = "." + language.ToLower();
            filtered = allFiles.Where(file => Path.GetExtension(file).ToLower() == extension);
        }

        return sort.ToLower() == "type" 
            ? filtered.OrderBy(f => Path.GetExtension(f)).ThenBy(f => Path.GetFileName(f)).ToList()
            : filtered.OrderBy(f => Path.GetFileName(f)).ToList();
    }
}