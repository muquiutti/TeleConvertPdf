namespace TeleConvertePdf.Interfaces;

public interface IPdfMerger
{
    Task MergePdfsAsync(string[] inputFiles, string outputFile);
    Task<Stream> MergePdfStreamsAsync(IEnumerable<Stream> inputStreams);
    Task MergePdfStreamsAsync(IEnumerable<Stream> inputStreams, string outputFile);
}