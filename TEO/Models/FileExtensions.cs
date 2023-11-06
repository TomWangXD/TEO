namespace TEO.Models;

public static class FileExtensions
{
    private static readonly List<string> windowsExtensions = new()
    {
        ".docx",
        ".docm",
        ".dotx",
        ".dotm",
        ".xlsx",
        ".xlsm",
        ".xltx",
        ".xltm",
        ".pptx",
        ".pptm",
        ".potx",
        ".potm",
        ".ppsx",
        ".ppsm",
        ".sldx",
        ".sldm",
        ".one",
    };

    private static readonly List<string> imageExtensions = new()
    {
        ".jpg",
        ".jpeg",
        ".png",
        ".gif",
        ".tiff",
        ".raw"
    };

    private static readonly List<string> commonExtensions = new()
    {
        ".pdf"
    };

    public static readonly List<string> PermittedList = windowsExtensions.Concat(imageExtensions).Concat(commonExtensions).Distinct().ToList();
}
