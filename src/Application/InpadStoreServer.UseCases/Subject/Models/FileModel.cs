namespace InpadStoreServer.UseCases.Subject.Models;


public class FileModel(byte[] fileContents, string contentType, string fileName)
{
    /// <summary>
    /// Array of bytes file
    /// </summary>
    public byte[] FileContents { get; set; } = fileContents;

    /// <summary>
    /// File content type
    /// </summary>
    public string ContentType { get; set; } = contentType;

    /// <summary>
    /// File name
    /// </summary>
    public string FileName { get; set; } = fileName;
}