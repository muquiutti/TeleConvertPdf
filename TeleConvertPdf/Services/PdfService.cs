using TeleConvertePdf.Interfaces;

namespace TeleConvertePdf.Services;

public class PdfService : IPdfService
{
    private readonly IPdfGenerator _generator;
    private readonly IPdfMerger _merger;

    public PdfService(IPdfGenerator generator, IPdfMerger merger)
    {
        _generator = generator ?? throw new ArgumentNullException(nameof(generator));
        _merger = merger ?? throw new ArgumentNullException(nameof(merger));
    }

    public async Task CreatePdfAsync(string fileName, string content)
    {
        await _generator.CreatePdfAsync(fileName, content);
    }

    public async Task<Stream> CreatePdfStreamAsync(string content)
    {
        return await _generator.GeneratePdfStreamAsync(content);
    }

    public async Task MergePdfsAsync(string[] inputFiles, string outputFile)
    {
        await _merger.MergePdfsAsync(inputFiles, outputFile);
    }

    public async Task<Stream> MergePdfStreamsAsync(IEnumerable<Stream> inputStreams)
    {
        return await _merger.MergePdfStreamsAsync(inputStreams);
    }

    public async Task MergePdfStreamsAsync(IEnumerable<Stream> inputStreams, string outputFile)
    {
        await _merger.MergePdfStreamsAsync(inputStreams, outputFile);
    }
}