namespace TeleConvertePdf.Interfaces;

public interface IPdfGenerator
{
    Task CreatePdfAsync(string fileName, string content);
    Task<Stream> GeneratePdfStreamAsync(string content);
}