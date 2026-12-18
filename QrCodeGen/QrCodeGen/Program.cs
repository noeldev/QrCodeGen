// SPDX-License-Identifier: GPL-3.0-or-later
// Copyright (C) 2026 Noël Danjou

using QrCodeGen.Cli;
using QrCodeGen.Configuration;
using QrCodeGen.Matrix;
using QrCodeGen.Payloads;
using QrCodeGen.Svg;
using QrCodeGen.Writers;
using System.Text;
using System.Xml.Linq;

TrySetUtf8Output();

Banner.Print();

IReadOnlyList<IPayloadOptionParser> parsers = PayloadParserRegistry.CreateDefaultParsers();
IReadOnlyList<IPayloadFormatter> formatters = PayloadFormatterRegistry.CreateDefaultFormatters();
IReadOnlyDictionary<PayloadFormat, IPayloadFormatter> formattersByFormat = PayloadFormatterRegistry.CreateDefaultFormatterMap();
IReadOnlyList<IOutputWriter> outputWriters = OutputWriterRegistry.CreateDefaultWriters();

var cliParser = new CliArgumentsParser(parsers, formatters, outputWriters);
var outputWriter = new CompositeOutputWriter(outputWriters);

try
{
    ParsedCliRequest request = cliParser.Parse(args);

    if (!formattersByFormat.TryGetValue(request.PayloadData.Format, out IPayloadFormatter? formatter))
        throw new InvalidOperationException($"No formatter registered for format '{request.PayloadData.Format}'.");

    string formattedPayload = formatter.FormatPayload(request.PayloadData);
    GenerationOptions options = request.Options with { Content = formattedPayload };

    var builder = new SvgDocumentBuilder(new NayukiMatrixGenerator(), new XmlSvgLogoEmbedder());
    XDocument svgDocument = builder.Build(options);
    outputWriter.Write(svgDocument, options);

    Console.WriteLine($"Generated {options.OutputFormat} QR code: {Path.GetFullPath(options.OutputPath)}");
    return 0;
}
catch (ArgumentException ex)
{
    Console.Error.WriteLine($"Argument error: {ex.Message}");
    Console.Error.WriteLine();
    cliParser.PrintUsage();
    return 1;
}
catch (Exception ex)
{
    Console.Error.WriteLine($"Error: {ex.Message}");
    return 2;
}

static void TrySetUtf8Output()
{
    try
    {
        Console.OutputEncoding = Encoding.UTF8;
    }
    catch (IOException)
    {
        // Output is redirected to a handle that rejects encoding changes.
    }
}
