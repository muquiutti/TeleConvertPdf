using TeleConvertePdf.Models;

namespace TeleConvertePdf.Interfaces;

public interface IPdfWriter
{
    Task WriteAsync(string fileName, IEnumerable<string[]> pages, PageSettings settings);
    Task<Stream> WriteToStreamAsync(IEnumerable<string[]> pages, PageSettings settings);
}