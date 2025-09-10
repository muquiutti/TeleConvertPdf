using System.Text;
using TeleConvertePdf.Interfaces;
using TeleConvertePdf.Models;

namespace TeleConvertePdf.Services;

public class TextProcessor : ITextProcessor
{
    private readonly PageSettings _settings;

    public TextProcessor(PageSettings settings)
    {
        _settings = settings ?? throw new ArgumentNullException(nameof(settings));
    }

    public IEnumerable<string[]> SplitContentIntoPages(string content)
    {
        // Primeiro, processa todo o conteúdo para fazer quebras automáticas
        var processedContent = ProcessContentWithAutomaticLineBreaks(content);
        
        var allLines = processedContent.Split('\n');
        var wrappedLines = new List<string>();

        foreach (var line in allLines)
        {
            wrappedLines.AddRange(WrapText(line));
        }

        var pages = new List<string[]>();
        
        for (int i = 0; i < wrappedLines.Count; i += _settings.LinesPerPage)
        {
            var pageLines = wrappedLines.Skip(i).Take(_settings.LinesPerPage).ToArray();
            pages.Add(pageLines);
        }

        if (pages.Count == 0)
        {
            pages.Add(new string[] { "" });
        }

        return pages;
    }

    private string ProcessContentWithAutomaticLineBreaks(string content)
    {
        var result = new StringBuilder();
        var maxCharsPerLine = CalculateMaxCharactersPerLine();
        
        var paragraphs = content.Split(new[] { "\n\n" }, StringSplitOptions.None);
        
        for (int i = 0; i < paragraphs.Length; i++)
        {
            var paragraph = paragraphs[i];
            
            // Processa cada parágrafo individualmente
            var processedParagraph = ProcessParagraphWithLineBreaks(paragraph, maxCharsPerLine);
            result.Append(processedParagraph);
            
            // Adiciona separação entre parágrafos (exceto no último)
            if (i < paragraphs.Length - 1)
            {
                result.Append("\n\n");
            }
        }
        
        return result.ToString();
    }

    private string ProcessParagraphWithLineBreaks(string paragraph, int maxCharsPerLine)
    {
        if (string.IsNullOrWhiteSpace(paragraph))
        {
            return paragraph;
        }

        var result = new StringBuilder();
        var lines = paragraph.Split('\n');
        
        for (int lineIndex = 0; lineIndex < lines.Length; lineIndex++)
        {
            var line = lines[lineIndex];
            
            if (line.Length <= maxCharsPerLine)
            {
                // Linha já está dentro do limite
                result.AppendLine(line);
            }
            else
            {
                // Linha precisa ser quebrada
                var brokenLines = BreakLongLine(line, maxCharsPerLine);
                foreach (var brokenLine in brokenLines)
                {
                    result.AppendLine(brokenLine);
                }
            }
        }
        
        // Remove a última quebra de linha extra
        if (result.Length > 0 && result[result.Length - 1] == '\n')
        {
            result.Length--;
        }
        
        return result.ToString();
    }

    private List<string> BreakLongLine(string line, int maxCharsPerLine)
    {
        var result = new List<string>();
        var words = line.Split(' ', StringSplitOptions.RemoveEmptyEntries);
        var currentLine = new StringBuilder();
        
        foreach (var word in words)
        {
            // Verifica se a palavra é muito longa para a linha
            if (word.Length > maxCharsPerLine)
            {
                // Se já tem conteúdo na linha atual, salva ela primeiro
                if (currentLine.Length > 0)
                {
                    result.Add(currentLine.ToString().TrimEnd());
                    currentLine.Clear();
                }
                
                // Quebra a palavra muito longa em pedaços
                var wordChunks = BreakLongWord(word, maxCharsPerLine);
                result.AddRange(wordChunks);
            }
            else
            {
                // Verifica se cabe na linha atual (considerando espaço)
                var spaceNeeded = currentLine.Length > 0 ? 1 : 0;
                
                if (currentLine.Length + spaceNeeded + word.Length <= maxCharsPerLine)
                {
                    // Cabe na linha atual
                    if (currentLine.Length > 0)
                    {
                        currentLine.Append(' ');
                    }
                    currentLine.Append(word);
                }
                else
                {
                    // Não cabe, precisa ir para próxima linha
                    if (currentLine.Length > 0)
                    {
                        result.Add(currentLine.ToString().TrimEnd());
                        currentLine.Clear();
                    }
                    currentLine.Append(word);
                }
            }
        }
        
        // Adiciona a última linha se tiver conteúdo
        if (currentLine.Length > 0)
        {
            result.Add(currentLine.ToString().TrimEnd());
        }
        
        return result;
    }

    private List<string> BreakLongWord(string word, int maxCharsPerLine)
    {
        var result = new List<string>();
        
        for (int i = 0; i < word.Length; i += maxCharsPerLine)
        {
            var chunkLength = Math.Min(maxCharsPerLine, word.Length - i);
            var chunk = word.Substring(i, chunkLength);
            result.Add(chunk);
        }
        
        return result;
    }

    private int CalculateMaxCharactersPerLine()
    {
        // Calcula baseado na largura útil e largura do caractere
        // Adiciona uma margem de segurança de 5% para evitar problemas de arredondamento
        var calculatedMax = (int)(_settings.UsableWidth / _settings.CharWidth);
        return (int)(calculatedMax * 0.95); // 5% de margem de segurança
    }

    public IEnumerable<string> WrapText(string text)
    {
        if (string.IsNullOrEmpty(text))
        {
            return new List<string> { text ?? "" };
        }

        // O texto já foi processado pelo sistema automático, então só retornamos como está
        return new List<string> { text };
    }

    public string EscapeString(string input)
    {
        if (string.IsNullOrEmpty(input))
            return "";

        var result = new StringBuilder();
        
        foreach (char c in input)
        {
            switch (c)
            {
                case '\\':
                    result.Append("\\\\");
                    break;
                case '(':
                    result.Append("\\(");
                    break;
                case ')':
                    result.Append("\\)");
                    break;
                case '\r':
                    break;
                case '\t':
                    result.Append("    ");
                    break;
                default:
                    result.Append(c);
                    break;
            }
        }
        
        return result.ToString();
    }

    public string[] ProcessText(string text)
    {
        throw new NotImplementedException();
    }
}