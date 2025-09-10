namespace TeleConvertePdf.Interfaces;

public interface ITextProcessor
{
    IEnumerable<string[]> SplitContentIntoPages(string content);
    IEnumerable<string> WrapText(string text);
    string EscapeString(string input);
    string[] ProcessText(string text);
}