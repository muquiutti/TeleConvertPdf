# TeleConvertPdf

Uma biblioteca .NET 8 para geração e manipulação de arquivos PDF a partir de uma string. 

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

var textoPDF1 = @"Teste usando a biblioteca iTTeleConvertePdfext7 para gerar PDFs em C#. 
Vestibulum nulla quam, imperdiet nec ornare at, euismod vitae ligula. Mauris hendrerit ex ipsum, consequat vehicula leo fringilla at. Fusce mattis orci in arcu efficitur laoreet. Morbi turpis diam, rutrum et nibh eu, varius ultricies risus. Vivamus at sollicitudin ligula, in tincidunt nibh. Donec luctus tellus sed lacus varius, ac sagittis eros convallis. In augue quam, consectetur nec magna a, malesuada suscipit libero. Mauris ut lectus cursus, fringilla nibh at, molestie lorem.";

var textoPDF2 = "Texto 2";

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

[![NuGet](https://img.shields.io/nuget/v/TelePdf.svg)](https://www.nuget.org/packages/TelePdf/)
