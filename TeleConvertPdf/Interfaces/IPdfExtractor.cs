namespace TeleConvertePdf.Interfaces;

public interface IPdfExtractor
{
    Task<string> ExtractTextAsync(string fileName);
    Task<string> ExtractTextFromStreamAsync(Stream pdfStream);
}