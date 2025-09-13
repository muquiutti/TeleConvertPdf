# TeleConvertPdf

Uma biblioteca .NET 8 para geração e manipulação de arquivos PDF a partir de uma string. 

[![NuGet](https://img.shields.io/nuget/v/TelePdf.svg)](https://www.nuget.org/packages/TelePdf/)

## 🚀 Características

- **Geração de PDFs**: Criação de documentos PDF a partir de texto
- **Mesclagem de PDFs**: Combinação de múltiplos arquivos PDF em um único documento
- **Suporte a Streams**: Trabalhe com PDFs em memória sem necessidade de arquivos temporários

## 📋 Requisitos

- .NET 8.0 ou superior

## Como Usar

```c#
using TeleConvertePdf.Interfaces;
using TeleConvertePdf.Models;
using TeleConvertePdf.Services;

var pageSettings = new PageSettings();
ITextProcessor textProcessor = new TextProcessor(pageSettings);
IPdfWriter pdfWriter = new PdfWriter();
IPdfExtractor pdfExtractor = new SimplePdfExtractor();
IPdfGenerator pdfGenerator = new PdfGenerator(textProcessor, pdfWriter, pageSettings);
IPdfMerger pdfMerger = new PdfMerger(pdfExtractor, pdfGenerator);
IPdfService pdfService = new PdfService(pdfGenerator, pdfMerger);

var textoPDF1 = @"São Paulo - a 'Era Telê'
No São Paulo viveu os melhores anos da sua carreira como treinador, conquistando muitos títulos pelo clube.

Encontrou um time que três meses antes tinha tido um desempenho pífio no Campeonato Paulista, com seu principal jogador - Raí, no banco.[25]";

var textoPDF2 = @"Foi campeão continental pela primeira vez na Copa Libertadores da América de 1992 — ao vencer o time argentino Newell's Old Boys, na disputa de pênaltis — realizada no Estádio do Morumbi. Telê armou o São Paulo em um esquema 4-2-2-2, com alta posse de bola, e que, comandado em campo por Raí, conquistaria o mundo.[27]

Em dezembro venceu o Palmeiras no primeiro jogo da final do Campeonato Paulista, viajou para o Japão, onde conquistou o título mundial de clubes de 1992, ao vencer o time do Barcelona de virada por 2–1 — com Stoichkov abrindo o placar para o Barcelona e Raí empatando o jogo e também marcando o gol do título mundial. Voltou para o Brasil e venceu também o segundo jogo da final do Paulistão, conquistando o bicampeonato consecutivo do Campeonato Paulista. Antes de acabar o ano de 1992, Telê foi premiado como o 'Melhor técnico da América do Sul de 1992'";

// Criação local dos PDFs
await pdfService.CreatePdfAsync("documento1.pdf", textoPDF1);
await pdfService.CreatePdfAsync("documento2.pdf", textoPDF2);

// Combinação dos PDFs criados
await pdfService.MergePdfsAsync(new[] { "documento1.pdf", "documento2.pdf" }, "documento_combinado.pdf");

// Exemplo usando método que retorna stream
using var pdfStream = await pdfService.CreatePdfStreamAsync(textoPDF1);

// Salvando o stream em arquivo para demonstração
using (var fileStream = new FileStream("documento_stream.pdf", FileMode.Create))
{
    await pdfStream.CopyToAsync(fileStream);
}

// Criar streams de PDFs individuais
var stream1 = await pdfService.CreatePdfStreamAsync(textoPDF1);
var stream2 = await pdfService.CreatePdfStreamAsync(textoPDF2);
var stream3 = await pdfService.CreatePdfStreamAsync("Terceiro");

var streams = new List<Stream> { stream1, stream2, stream3 };

// Combinar streams em um único PDF
using var mergedStream = await pdfService.MergePdfStreamsAsync(streams);

// Salvar o resultado
using (var fileStream = new FileStream("documento_streams_combinado.pdf", FileMode.Create))
{
    await mergedStream.CopyToAsync(fileStream);
}

// Versão alternativa: combinar streams e salvar diretamente em arquivo
Console.WriteLine("\n=== Combinando Streams e salvando diretamente ===");
stream1.Position = 0; // Resetar posições dos streams
stream2.Position = 0;
stream3.Position = 0;

await pdfService.MergePdfStreamsAsync(streams, "documento_streams_direto.pdf");

// Cleanup
stream1.Dispose();
stream2.Dispose();
stream3.Dispose();
```
