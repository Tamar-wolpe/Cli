using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace clibndl.Tests;

[TestClass]
public class FileSelectionTests
{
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

        // Assert - בדיקה (כאן השתמשנו בהמלצות של הטרמינל)
        Assert.HasCount(1, result, "התוכנה צריכה למצוא רק קובץ אחד"); // מחליף את AreEqual
        Assert.EndsWith("code.cs", result[0], "הקובץ שנמצא חייב להיות code.cs");        // ניקיון
        Directory.Delete(tempPath, true);
    }
}