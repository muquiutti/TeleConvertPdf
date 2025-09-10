using System.Text;
using TeleConvertePdf.Interfaces;
using TeleConvertePdf.Models;

namespace TeleConvertePdf.Services;

public class PdfWriter : IPdfWriter
{
    private List<long> _objectOffsets = new();

    public async Task WriteAsync(string fileName, IEnumerable<string[]> pages, PageSettings settings)
    {
        using var fileStream = new FileStream(fileName, FileMode.Create);
        using var writer = new BinaryWriter(fileStream);

        _objectOffsets.Clear();
        var pagesList = pages.ToList();

        await WritePdfStructureAsync(writer, pagesList, settings);
    }

    public async Task<Stream> WriteToStreamAsync(IEnumerable<string[]> pages, PageSettings settings)
    {
        var memoryStream = new MemoryStream();
        using var writer = new BinaryWriter(memoryStream, Encoding.ASCII, leaveOpen: true);

        _objectOffsets.Clear();
        var pagesList = pages.ToList();

        await WritePdfStructureAsync(writer, pagesList, settings);
        
        memoryStream.Position = 0;
        return memoryStream;
    }

    private async Task WritePdfStructureAsync(BinaryWriter writer, List<string[]> pages, PageSettings settings)
    {
        // Cabeçalho PDF
        WriteStringAscii(writer, "%PDF-1.4\n");
        WriteStringAscii(writer, "%âãÏÓ\n");

        // Objeto 1: Catálogo
        _objectOffsets.Add(writer.BaseStream.Position);
        WriteStringAscii(writer, "1 0 obj\n<<\n/Type /Catalog\n/Pages 2 0 R\n>>\nendobj\n\n");

        // Objeto 2: Páginas (nó raiz)
        _objectOffsets.Add(writer.BaseStream.Position);
        WriteStringAscii(writer, "2 0 obj\n<<\n/Type /Pages\n");
        
        var pageRefs = string.Join(" ", Enumerable.Range(3, pages.Count).Select(i => $"{i} 0 R"));
        WriteStringAscii(writer, $"/Kids [{pageRefs}]\n/Count {pages.Count}\n>>\nendobj\n\n");

        // Objetos de página e conteúdo
        await WritePageObjectsAsync(writer, pages, settings);
        await WriteFontObjectAsync(writer, pages.Count);
        await WriteXrefAndTrailerAsync(writer);
    }

    private async Task WritePageObjectsAsync(BinaryWriter writer, List<string[]> pages, PageSettings settings)
    {
        int pageObjectStart = 3;
        int contentObjectStart = pageObjectStart + pages.Count;
        int fontObjectNumber = contentObjectStart + pages.Count;

        // Objetos das páginas
        for (int i = 0; i < pages.Count; i++)
        {
            _objectOffsets.Add(writer.BaseStream.Position);
            int pageObjectNumber = pageObjectStart + i;
            int contentObjectNumber = contentObjectStart + i;
            
            WriteStringAscii(writer, $"{pageObjectNumber} 0 obj\n<<\n/Type /Page\n/Parent 2 0 R\n");
            WriteStringAscii(writer, "/MediaBox [0 0 612 792]\n/Resources <<\n  /Font <<\n");
            WriteStringAscii(writer, $"    /F1 {fontObjectNumber} 0 R\n  >>\n>>\n");
            WriteStringAscii(writer, $"/Contents {contentObjectNumber} 0 R\n>>\nendobj\n\n");
        }

        // Objetos de conteúdo das páginas
        for (int i = 0; i < pages.Count; i++)
        {
            _objectOffsets.Add(writer.BaseStream.Position);
            int contentObjectNumber = contentObjectStart + i;
            
            var pageContent = CreatePageContent(pages[i], settings);
            var contentBytes = Encoding.GetEncoding("ISO-8859-1").GetBytes(pageContent);

            WriteStringAscii(writer, $"{contentObjectNumber} 0 obj\n<<\n/Length {contentBytes.Length}\n>>\nstream\n");
            writer.Write(contentBytes);
            WriteStringAscii(writer, "\nendstream\nendobj\n\n");
        }
    }

    private async Task WriteFontObjectAsync(BinaryWriter writer, int pageCount)
    {
        int fontObjectNumber = 3 + pageCount * 2;
        _objectOffsets.Add(writer.BaseStream.Position);
        WriteStringAscii(writer, $"{fontObjectNumber} 0 obj\n<<\n/Type /Font\n/Subtype /Type1\n");
        WriteStringAscii(writer, "/BaseFont /Helvetica\n/Encoding /WinAnsiEncoding\n>>\nendobj\n\n");
    }

    private async Task WriteXrefAndTrailerAsync(BinaryWriter writer)
    {
        long xrefOffset = writer.BaseStream.Position;
        WriteStringAscii(writer, "xref\n");
        WriteStringAscii(writer, $"0 {_objectOffsets.Count + 1}\n");
        WriteStringAscii(writer, "0000000000 65535 f \n");
        
        foreach (var offset in _objectOffsets)
        {
            WriteStringAscii(writer, $"{offset:D10} 00000 n \n");
        }

        WriteStringAscii(writer, "trailer\n<<\n");
        WriteStringAscii(writer, $"/Size {_objectOffsets.Count + 1}\n/Root 1 0 R\n>>\n");
        WriteStringAscii(writer, $"startxref\n{xrefOffset}\n%%EOF");
    }

    private string CreatePageContent(string[] lines, PageSettings settings)
    {
        var content = new StringBuilder();
        content.AppendLine("BT");
        content.AppendLine("/F1 12 Tf");
        content.AppendLine($"{settings.LeftMargin} {settings.TopMargin} Td");

        for (int i = 0; i < lines.Length; i++)
        {
            if (i > 0)
            {
                content.AppendLine($"0 -{settings.LineHeight} Td");
            }
            content.AppendLine($"({EscapeForPdf(lines[i])}) Tj");
        }

        content.AppendLine("ET");
        return content.ToString();
    }

    private string EscapeForPdf(string input)
    {
        return input?.Replace("\\", "\\\\")
                   .Replace("(", "\\(")
                   .Replace(")", "\\)") ?? "";
    }

    private void WriteStringAscii(BinaryWriter writer, string text)
    {
        var bytes = Encoding.ASCII.GetBytes(text);
        writer.Write(bytes);
    }
}