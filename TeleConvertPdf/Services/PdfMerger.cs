using System.Text;
using TeleConvertePdf.Interfaces;

namespace TeleConvertePdf.Services;

public class PdfMerger : IPdfMerger
{
    private readonly IPdfExtractor _extractor;
    private readonly IPdfGenerator _generator;

    public PdfMerger(IPdfExtractor extractor, IPdfGenerator generator)
    {
        _extractor = extractor ?? throw new ArgumentNullException(nameof(extractor));
        _generator = generator ?? throw new ArgumentNullException(nameof(generator));
    }

    public async Task MergePdfsAsync(string[] inputFiles, string outputFile)
    {
        var allContent = new StringBuilder();

        foreach (var file in inputFiles)
        {
            var content = await _extractor.ExtractTextAsync(file);
            allContent.AppendLine(content);
            allContent.AppendLine("\n--- NOVO DOCUMENTO ---\n");
        }

        await _generator.CreatePdfAsync(outputFile, allContent.ToString());
    }

    public async Task<Stream> MergePdfStreamsAsync(IEnumerable<Stream> inputStreams)
    {
        if (inputStreams == null)
            throw new ArgumentNullException(nameof(inputStreams));

        var allContent = new StringBuilder();
        var streamsList = inputStreams.ToList();

        if (!streamsList.Any())
            throw new ArgumentException("Pelo menos um stream deve ser fornecido", nameof(inputStreams));

        foreach (var stream in streamsList)
        {
            if (stream == null)
                continue;

            // Resetar posição do stream para o início
            stream.Position = 0;
            
            var content = await _extractor.ExtractTextFromStreamAsync(stream);
            allContent.AppendLine(content);
            allContent.AppendLine("\n--- NOVO DOCUMENTO ---\n");
        }

        return await _generator.GeneratePdfStreamAsync(allContent.ToString());
    }

    public async Task MergePdfStreamsAsync(IEnumerable<Stream> inputStreams, string outputFile)
    {
        using var mergedStream = await MergePdfStreamsAsync(inputStreams);
        
        using var fileStream = new FileStream(outputFile, FileMode.Create);
        await mergedStream.CopyToAsync(fileStream);
    }
}