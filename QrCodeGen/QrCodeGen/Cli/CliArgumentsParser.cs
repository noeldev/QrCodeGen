// SPDX-License-Identifier: GPL-3.0-or-later
// Copyright (C) 2026 Noël Danjou

using QrCodeGen.Configuration;
using QrCodeGen.Payloads;
using QrCodeGen.Writers;
using System.Globalization;

namespace QrCodeGen.Cli;

public sealed record ParsedCliRequest(
    GenerationOptions Options,
    IPayloadData PayloadData);

public sealed class CliArgumentsParser
{
    private readonly Dictionary<string, IPayloadOptionParser> _parsersBySwitch;
    private readonly IReadOnlyList<IPayloadOptionParser> _orderedParsers;
    private readonly Dictionary<PayloadFormat, string> _prefixesByFormat;
    private readonly Dictionary<OutputFormat, IOutputWriter> _writersByFormat;
    private readonly Dictionary<string, OutputFormat> _formatsByExtension;

    public CliArgumentsParser(
        IEnumerable<IPayloadOptionParser> payloadParsers,
        IEnumerable<IPayloadFormatter> payloadFormatters,
        IEnumerable<IOutputWriter> outputWriters)
    {
        ArgumentNullException.ThrowIfNull(payloadParsers);
        ArgumentNullException.ThrowIfNull(payloadFormatters);
        ArgumentNullException.ThrowIfNull(outputWriters);

        _orderedParsers = payloadParsers.ToList();
        _parsersBySwitch = BuildSwitchMap(_orderedParsers);
        _prefixesByFormat = BuildPrefixMap(payloadFormatters);
        (_writersByFormat, _formatsByExtension) = BuildWriterMaps(outputWriters);
    }

    public ParsedCliRequest Parse(string[] args)
    {
        ArgumentNullException.ThrowIfNull(args);

        var reader = new OptionReader(args);
        IPayloadData? payloadData = null;

        string? logoPath = null;
        string? outputPath = null;
        OutputFormat? explicitOutputFormat = null;
        int? sizePixels = null;
        int quietZoneModules = 4;
        double logoScaleRatio = 0.28;
        int logoClearanceModules = 1;
        string foregroundColor = "#000";
        string backgroundColor = "#fff";

        while (reader.HasMore)
        {
            string option = reader.Current;

            if (_parsersBySwitch.TryGetValue(option, out IPayloadOptionParser? parser))
            {
                if (payloadData is not null)
                    throw new ArgumentException($"Payload type '{option}' cannot be combined with another payload type.");

                reader.Skip();
                payloadData = parser.Parse(reader);
                continue;
            }

            switch (option)
            {
                case "--logo" or "-l":
                    logoPath = reader.ReadValue();
                    break;
                case "--output" or "-o":
                    outputPath = reader.ReadValue();
                    break;
                case "--format" or "-f":
                    string rawFormat = reader.ReadValue();
                    if (!Enum.TryParse<OutputFormat>(rawFormat, ignoreCase: true, out OutputFormat parsedFormat))
                        throw new ArgumentException($"Invalid output format '{rawFormat}'. Expected 'svg' or 'png'.", nameof(args));
                    explicitOutputFormat = parsedFormat;
                    break;
                case "--size" or "-s":
                    string rawSize = reader.ReadValue();
                    if (!int.TryParse(rawSize, CultureInfo.InvariantCulture, out int parsedSize) || parsedSize <= 0)
                        throw new ArgumentException($"Invalid positive integer '{rawSize}' for '{option}'.", nameof(args));
                    sizePixels = parsedSize;
                    break;
                case "--quiet-zone" or "-q":
                    string rawQuiet = reader.ReadValue();
                    if (!int.TryParse(rawQuiet, CultureInfo.InvariantCulture, out quietZoneModules))
                        throw new ArgumentException($"Invalid integer value '{rawQuiet}' for '{option}'.", nameof(args));
                    break;
                case "--logo-ratio" or "-r":
                    string rawRatio = reader.ReadValue();
                    if (!double.TryParse(rawRatio, CultureInfo.InvariantCulture, out logoScaleRatio))
                        throw new ArgumentException($"Invalid numeric value '{rawRatio}' for '{option}'.", nameof(args));
                    break;
                case "--clearance" or "-c":
                    string rawClearance = reader.ReadValue();
                    if (!int.TryParse(rawClearance, CultureInfo.InvariantCulture, out logoClearanceModules))
                        throw new ArgumentException($"Invalid integer value '{rawClearance}' for '{option}'.", nameof(args));
                    break;
                case "--fg":
                    foregroundColor = reader.ReadValue();
                    break;
                case "--bg":
                    backgroundColor = reader.ReadValue();
                    break;
                default:
                    throw new ArgumentException($"Unknown or out-of-context option '{option}'.", nameof(args));
            }
        }

        if (payloadData is null)
            throw new ArgumentException("A payload mode (--raw, --url, --vcard, --wifi, or --epc) is required.", nameof(args));

        OutputFormat resolvedFormat = explicitOutputFormat
                    ?? ResolveFormatFromPath(outputPath)
                    ?? OutputFormat.Svg;
        string resolvedOutputPath = ResolveOutputPath(outputPath, payloadData.Format, resolvedFormat);

        var options = new GenerationOptions
        {
            Content = string.Empty,
            OutputPath = resolvedOutputPath,
            OutputFormat = resolvedFormat,
            SizePixels = sizePixels,
            LogoSvgPath = string.IsNullOrWhiteSpace(logoPath) ? null : logoPath,
            QuietZoneModules = quietZoneModules,
            LogoScaleRatio = logoScaleRatio,
            LogoClearanceModules = logoClearanceModules,
            ForegroundColor = foregroundColor,
            BackgroundColor = backgroundColor
        };

        return new ParsedCliRequest(options, payloadData);
    }

    private OutputFormat? ResolveFormatFromPath(string? outputPath)
    {
        if (string.IsNullOrWhiteSpace(outputPath))
            return null;

        string extension = Path.GetExtension(outputPath);
        if (string.IsNullOrEmpty(extension))
            return null;

        return _formatsByExtension.TryGetValue(extension, out OutputFormat format)
            ? format
            : null;
    }

    private string ResolveOutputPath(string? outputPath, PayloadFormat payloadFormat, OutputFormat outputFormat)
    {
        string defaultFileName = BuildDefaultFileName(payloadFormat, outputFormat);

        if (string.IsNullOrWhiteSpace(outputPath))
            return defaultFileName;

        bool endsWithSeparator =
            outputPath.EndsWith(Path.DirectorySeparatorChar) ||
            outputPath.EndsWith(Path.AltDirectorySeparatorChar);

        bool isExistingDirectory = Directory.Exists(outputPath);

        // Treat paths ending with '/' or '\', or pointing to an existing directory without an extension, as a target folder.
        if (endsWithSeparator || (isExistingDirectory && string.IsNullOrEmpty(Path.GetExtension(outputPath))))
            return Path.Combine(outputPath, defaultFileName);

        return outputPath;
    }

    private string BuildDefaultFileName(PayloadFormat payloadFormat, OutputFormat outputFormat)
    {
        if (!_prefixesByFormat.TryGetValue(payloadFormat, out string? prefix) || string.IsNullOrWhiteSpace(prefix))
            throw new ArgumentOutOfRangeException(nameof(payloadFormat), $"No default filename prefix registered for payload format '{payloadFormat}'.");

        if (!_writersByFormat.TryGetValue(outputFormat, out IOutputWriter? writer))
            throw new ArgumentOutOfRangeException(nameof(outputFormat), $"No output writer registered for format '{outputFormat}'.");

        return $"{prefix}-qr-code{writer.FileExtension}";
    }

    private static Dictionary<string, IPayloadOptionParser> BuildSwitchMap(IEnumerable<IPayloadOptionParser> parsers)
    {
        var map = new Dictionary<string, IPayloadOptionParser>(StringComparer.Ordinal);

        foreach (var parser in parsers)
        {
            ArgumentNullException.ThrowIfNull(parser);
            if (string.IsNullOrWhiteSpace(parser.PrimarySwitch))
                throw new ArgumentException($"Parser for '{parser.Format}' must define a non-empty PrimarySwitch.", nameof(parsers));

            if (!map.TryAdd(parser.PrimarySwitch, parser))
                throw new ArgumentException($"Duplicate payload parser registered for switch '{parser.PrimarySwitch}'.", nameof(parsers));
        }

        return map;
    }

    private static Dictionary<PayloadFormat, string> BuildPrefixMap(IEnumerable<IPayloadFormatter> formatters)
    {
        var map = new Dictionary<PayloadFormat, string>();

        foreach (var formatter in formatters)
        {
            ArgumentNullException.ThrowIfNull(formatter);
            if (string.IsNullOrWhiteSpace(formatter.DefaultFilePrefix))
                throw new ArgumentException($"Formatter for '{formatter.Format}' must define a non-empty DefaultFilePrefix.", nameof(formatters));

            if (!map.TryAdd(formatter.Format, formatter.DefaultFilePrefix))
                throw new ArgumentException($"Duplicate payload formatter registered for format '{formatter.Format}'.", nameof(formatters));
        }

        return map;
    }

    private static (Dictionary<OutputFormat, IOutputWriter>, Dictionary<string, OutputFormat>) BuildWriterMaps(
            IEnumerable<IOutputWriter> writers)
    {
        var byFormat = new Dictionary<OutputFormat, IOutputWriter>();
        var byExtension = new Dictionary<string, OutputFormat>(StringComparer.OrdinalIgnoreCase);

        foreach (var writer in writers)
        {
            ArgumentNullException.ThrowIfNull(writer);
            if (!byFormat.TryAdd(writer.Format, writer))
                throw new ArgumentException($"Duplicate output writer registered for format '{writer.Format}'.", nameof(writers));

            if (!string.IsNullOrWhiteSpace(writer.FileExtension))
                byExtension.TryAdd(writer.FileExtension, writer.Format);
        }

        return (byFormat, byExtension);
    }

    public void PrintUsage()
    {
        Console.WriteLine("Usage: QrCodeGen [<options>] <type> [<params>]");
        Console.WriteLine();
        Console.WriteLine("Mutually exclusive payload types (<type> [<params>]):");
        foreach (var parser in _orderedParsers)
        {
            Console.WriteLine(parser.GetHelpText());
        }

        Console.WriteLine("""

            Global options ([<options>]):
              -o, --output <path>            Output file path (optional; defaults to <type>-qr-code.svg or .png).
              -f, --format <svg|png>         Explicit output format (default: svg).
              -s, --size <int>               Width/height in pixels: of the PNG (default: 1024), or
                                             written on the SVG (default: none, viewBox only).
              -l, --logo <path.svg>          Optional vector logo SVG path.
              -q, --quiet-zone <int>         Quiet zone in modules (default: 4).
              -r, --logo-ratio <double>      Logo width ratio (default: 0.28).
              -c, --clearance <int>          Logo clearance in modules (default: 1).
              --fg <hex/color>               Foreground color (default: #000).
              --bg <hex/color|none>          Background color or 'none' for transparent (default: #fff).
            """);
    }
}
