using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace clibndl.Tests;

[TestClass]
public class FileSelectionTests
{
    // טסט 1: בודק שהתוכנה מוצאת רק את קבצי השפה שביקשנו
    [TestMethod]
    public void Test_GetMatchingFiles_FiltersCorrectLanguages()
    {
        // Arrange - הכנה
        string tempPath = Path.Combine(Path.GetTempPath(), "TestFiles_" + Guid.NewGuid());
        Directory.CreateDirectory(tempPath);
        File.WriteAllText(Path.Combine(tempPath, "code.cs"), "content");
        File.WriteAllText(Path.Combine(tempPath, "image.png"), "content");
        
        string[] excluded = { "bin" };

        // Act - פעולה
        var result = FileProcessor.GetMatchingFiles(tempPath, "cs", excluded);

        // Assert - בדיקה
        Assert.HasCount(1, result, "התוכנה צריכה למצוא רק קובץ אחד");
        Assert.EndsWith("code.cs", result[0], "הקובץ שנמצא חייב להיות code.cs");

        // ניקיון
        Directory.Delete(tempPath, true);
    }

    // טסט 2: בודק שהתוכנה מתעלמת מתיקיות "זבל" כמו bin
    [TestMethod]
    public void Test_GetMatchingFiles_ExcludesSpecificFolders()
    {
        // Arrange - הכנה
        string tempPath = Path.Combine(Path.GetTempPath(), "FilterTest_" + Guid.NewGuid());
        string binPath = Path.Combine(tempPath, "bin");
        Directory.CreateDirectory(binPath);
        
        // קובץ בתוך bin (אמור להיחסם)
        File.WriteAllText(Path.Combine(binPath, "ignored.cs"), "content");
        // קובץ בחוץ (אמור להילקח)
        File.WriteAllText(Path.Combine(tempPath, "included.cs"), "content");

        string[] excluded = { "bin" };

        // Act - פעולה
        var result = FileProcessor.GetMatchingFiles(tempPath, "cs", excluded);

        // Assert - בדיקה
        Assert.HasCount(1, result, "התוכנה הייתה צריכה להתעלם מהקובץ שבתוך תיקיית bin");
        Assert.EndsWith("included.cs", result[0], "הקובץ היחיד שנמצא חייב להיות included.cs");

        // ניקיון
        Directory.Delete(tempPath, true);
    }
}