namespace TeleConvertePdf.Interfaces;

public interface IPdfService
{
    Task CreatePdfAsync(string fileName, string content);
    Task<Stream> CreatePdfStreamAsync(string content);
    Task MergePdfsAsync(string[] inputFiles, string outputFile);
    Task<Stream> MergePdfStreamsAsync(IEnumerable<Stream> inputStreams);
    Task MergePdfStreamsAsync(IEnumerable<Stream> inputStreams, string outputFile);
}