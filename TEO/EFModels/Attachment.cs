using Indium.Common.Modules.Attachments;
using Microsoft.AspNetCore.Components.Forms;

namespace TEO.EFModels;

[Table("TEO_Attachments")]
public partial class Attachment : IAttachment
{
    [NotMapped]
    private readonly IBrowserFile? _file;
    [NotMapped]
    private readonly IJSRuntime _jsRuntime = null!;
    [NotMapped]
    private const int pathLimit = 260;

    /// Include all IBrowserFile properties
    [NotMapped]
    public string Name => $"{FileName}{FileExtension}";
    [NotMapped]
    public DateTimeOffset LastModified { get; set; }
    [NotMapped]
    public long Size { get; set; }
    [NotMapped]
    public string ContentType { get; set; } = null!;

    /// Include all IAttachment properties
    public Guid GKey { get; set; } = Guid.NewGuid();
    [StringLength(pathLimit)]
    public string FileName { get; set; } = null!;
    [StringLength(10)]
    public string FileExtension { get; set; } = null!;

    /// <summary>
    /// The folder where the file is stored
    /// </summary>
    /// <see cref="https://learn.microsoft.com/en-us/windows/win32/fileio/maximum-file-path-limitation"/>
    [StringLength(pathLimit)]
    public string FolderPath { get; set; } = null!;

    /// <summary>
    /// The entire path where the file is stored.
    /// Includes folder, file, and extension
    /// </summary>
    [NotMapped]
    private string FilePath => Path.Combine(FolderPath, $"{GKey}{FileExtension}");

    /// <summary>
    /// Limit the file size to a maximum number of bytes
    /// </summary>
    public long FileSizeLimit { get; set; } = 1024 * 1024 * 5; // Byte -> KB -> MB

    //----------------------------------------------------------

    [Key]
    public int Id { get; set; }

    public int TEOId { get; set; }
}
