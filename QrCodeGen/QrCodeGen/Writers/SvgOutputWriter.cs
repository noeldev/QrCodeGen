// SPDX-License-Identifier: GPL-3.0-or-later
// Copyright (C) 2026 Noël Danjou

using System.Text;
using System.Xml;
using System.Xml.Linq;
using QrCodeGen.Configuration;

namespace QrCodeGen.Writers;

public sealed class SvgOutputWriter : IOutputWriter
{
    public OutputFormat Format => OutputFormat.Svg;
    public string FileExtension => ".svg";

    public void Write(XDocument svgDocument, GenerationOptions options)
    {
        ArgumentNullException.ThrowIfNull(svgDocument);
        ArgumentNullException.ThrowIfNull(options);

        EnsureOutputDirectory(options.OutputPath);

        var writerSettings = new XmlWriterSettings
        {
            Indent = false,
            OmitXmlDeclaration = false,
            Encoding = Encoding.UTF8
        };

        using var writer = XmlWriter.Create(options.OutputPath, writerSettings);
        svgDocument.Save(writer);
    }

    private static void EnsureOutputDirectory(string outputPath)
    {
        string? directory = Path.GetDirectoryName(Path.GetFullPath(outputPath));
        if (!string.IsNullOrEmpty(directory))
            Directory.CreateDirectory(directory);
    }
}