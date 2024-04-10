using Microsoft.AspNetCore.Components.Forms;

namespace TEO.EFModels;

/// <summary>
/// This code was pulled from Indium.Common AttachmentModel
/// </summary>
public partial class Attachment
{
    public Attachment() { }

    /// <summary>
    /// Default constructor
    /// </summary>
    /// <param name="jsRuntime"></param>
    public Attachment(string folderPath, IJSRuntime jsRuntime)
    {
        _jsRuntime = jsRuntime;
        FolderPath = folderPath;
    }

    /// <summary>
    /// Convert any IBrowserFile to the AttachmentModel
    /// </summary>
    /// <param name="file"></param>
    /// <param name="jsRuntime"></param>
    public Attachment(IBrowserFile file, IJSRuntime jsRuntime)
    {
        _file = file;
        _jsRuntime = jsRuntime;

        LastModified = file.LastModified;
        Size = file.Size;
        ContentType = file.ContentType;

        FileName = Path.GetFileNameWithoutExtension(file.Name);
        FileExtension = Path.GetExtension(file.Name);
    }

    /// <summary>
    /// Add JSRuntime to record from database
    /// </summary>
    /// <param name="attachment"></param>
    /// <param name="jsRuntime"></param>
    public Attachment(Attachment attachment, IJSRuntime jsRuntime)
    {
        Id = attachment.Id;
        GKey = attachment.GKey;
        FileName = attachment.FileName;
        FileExtension = attachment.FileExtension;
        FileSizeLimit = attachment.FileSizeLimit;
        FolderPath = attachment.FolderPath;
        TEOId = attachment.TEOId;
        _jsRuntime = jsRuntime;
    }

    public Stream OpenReadStream(long maxAllowedSize = 1024 * 1024 * 5, CancellationToken cancellationToken = default)
    {
        return _file?.OpenReadStream(maxAllowedSize, cancellationToken) ?? throw new Exception("No file has been uploaded");
    }

    /// <summary>
    /// Exposed function to set File Path without access to it
    /// </summary>
    /// <param name="filePath"></param>
    public void SetUploadFolder(string folderPath) => FolderPath = folderPath;

    public async Task UploadAttachment(string folderPath)
    {
        try
        {
            if (folderPath.Length > pathLimit)
            {
                throw new PathTooLongException($"Path length is {folderPath.Length} but the limit is {pathLimit}");
            }
            if (folderPath.Length < 1)
            {
                throw new ArgumentException("Must provide folder path for file upload");
            }

            SetUploadFolder(folderPath);
            await using FileStream fs = new(FilePath, FileMode.Create);
            await OpenReadStream(FileSizeLimit).CopyToAsync(fs);
        }
        catch (Exception ex)
        {
            throw new Exception(ex.Message);
        }
    }

    /// <summary>
    /// Returns true if attachment deletes properly
    /// </summary>
    /// <returns></returns>
    public bool DeleteAttachment()
    {
        try
        {
            if (!File.Exists(FilePath))
            {
                throw new FileNotFoundException($"File not found at the following path: {FilePath}");
            }

            File.Delete(FilePath);
            return true;
        }
        catch (Exception ex)
        {
            throw new Exception(ex.Message);
        }
    }

    /// <summary>
    /// Uses JSRuntime to download file to computer
    /// </summary>
    /// <returns></returns>
    public async Task DownloadAttachment()
    {
        try
        {
            if (!File.Exists(FilePath))
            {
                throw new FileNotFoundException($"File not found at the following path: {FilePath}");
            }
            using FileStream fs = new(FilePath, FileMode.Open, FileAccess.Read);
            using DotNetStreamReference dotNetStream = new(fs);

            await _jsRuntime.InvokeVoidAsync("downloadFileFromStream", Name, dotNetStream);
        }
        catch (Exception ex)
        {
            throw new Exception(ex.Message);
        }
    }
}