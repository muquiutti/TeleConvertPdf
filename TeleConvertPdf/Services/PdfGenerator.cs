using TeleConvertePdf.Interfaces;
using TeleConvertePdf.Models;

namespace TeleConvertePdf.Services;

public class PdfGenerator : IPdfGenerator
{
    private readonly ITextProcessor _textProcessor;
    private readonly IPdfWriter _pdfWriter;
    private readonly PageSettings _settings;

    public PdfGenerator(ITextProcessor textProcessor, IPdfWriter pdfWriter, PageSettings settings)
    {
        _textProcessor = textProcessor ?? throw new ArgumentNullException(nameof(textProcessor));
        _pdfWriter = pdfWriter ?? throw new ArgumentNullException(nameof(pdfWriter));
        _settings = settings ?? throw new ArgumentNullException(nameof(settings));
    }

    public async Task CreatePdfAsync(string fileName, string content)
    {
        var pages = _textProcessor.SplitContentIntoPages(content);
        await _pdfWriter.WriteAsync(fileName, pages, _settings);
    }

    public async Task<Stream> GeneratePdfStreamAsync(string content)
    {
        var pages = _textProcessor.SplitContentIntoPages(content);
        return await _pdfWriter.WriteToStreamAsync(pages, _settings);
    }
}