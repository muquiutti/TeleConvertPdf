using TeleConvertePdf.Interfaces;
using System.Text;

namespace TeleConvertePdf.Services;

public class SimplePdfExtractor : IPdfExtractor
{
    public async Task<string> ExtractTextAsync(string fileName)
    {
        return await Task.Run(() => ExtractTextFromPdfFile(fileName));
    }

    public async Task<string> ExtractTextFromStreamAsync(Stream pdfStream)
    {
        return await Task.Run(() => ExtractTextFromPdfStream(pdfStream));
    }

    private string ExtractTextFromPdfFile(string fileName)
    {
        try
        {
            if (!File.Exists(fileName))
            {
                return "Arquivo não encontrado";
            }

            using var fileStream = new FileStream(fileName, FileMode.Open, FileAccess.Read);
            return ExtractTextFromPdfStream(fileStream);
        }
        catch (Exception ex)
        {
            return $"Erro ao extrair texto: {ex.Message}";
        }
    }

    private string ExtractTextFromPdfStream(Stream pdfStream)
    {
        try
        {
            var content = new StringBuilder();
            
            // Ler todo o conteúdo do stream
            using var reader = new BinaryReader(pdfStream, Encoding.GetEncoding("ISO-8859-1"), leaveOpen: true);
            var fileBytes = reader.ReadBytes((int)pdfStream.Length);
            var fileContent = Encoding.GetEncoding("ISO-8859-1").GetString(fileBytes);

            // Buscar por streams de conteúdo no PDF
            var streamPattern = "stream\n";
            var endStreamPattern = "\nendstream";
            
            int startIndex = 0;
            while (true)
            {
                int streamStart = fileContent.IndexOf(streamPattern, startIndex);
                if (streamStart == -1) break;

                int streamEnd = fileContent.IndexOf(endStreamPattern, streamStart);
                if (streamEnd == -1) break;

                // Extrair o conteúdo do stream
                string streamContent = fileContent.Substring(
                    streamStart + streamPattern.Length,
                    streamEnd - streamStart - streamPattern.Length);

                // Processar comandos PDF para extrair texto
                var extractedText = ExtractTextFromPdfContent(streamContent);
                if (!string.IsNullOrWhiteSpace(extractedText))
                {
                    content.AppendLine(extractedText);
                }

                startIndex = streamEnd + endStreamPattern.Length;
            }

            return content.ToString().Trim();
        }
        catch (Exception ex)
        {
            return $"Erro ao extrair texto: {ex.Message}";
        }
    }

    private string ExtractTextFromPdfContent(string streamContent)
    {
        var extractedText = new StringBuilder();
        var lines = streamContent.Split('\n');

        foreach (var line in lines)
        {
            var trimmedLine = line.Trim();
            
            // Buscar por comandos Tj que contém texto
            if (trimmedLine.Contains(") Tj"))
            {
                // Extrair texto entre parênteses
                int startParen = trimmedLine.IndexOf('(');
                int endParen = trimmedLine.LastIndexOf(')');
                
                if (startParen != -1 && endParen != -1 && endParen > startParen)
                {
                    string text = trimmedLine.Substring(startParen + 1, endParen - startParen - 1);
                    
                    // Decodificar escape sequences
                    text = text.Replace("\\(", "(")
                              .Replace("\\)", ")")
                              .Replace("\\\\", "\\");
                    
                    // Pular texto que é só "Página" (numeração)
                    if (text != "Página" && !string.IsNullOrWhiteSpace(text))
                    {
                        extractedText.AppendLine(text);
                    }
                }
            }
        }

        return extractedText.ToString();
    }
}