// SPDX-License-Identifier: GPL-3.0-or-later
// Copyright (C) 2026 Noël Danjou

using System.Xml.Linq;
using QrCodeGen.Configuration;

namespace QrCodeGen.Writers;

public sealed class CompositeOutputWriter(IEnumerable<IOutputWriter> writers)
{
    private readonly Dictionary<OutputFormat, IOutputWriter> _writersByFormat = BuildWriterMap(writers);

    public void Write(XDocument svgDocument, GenerationOptions options)
    {
        ArgumentNullException.ThrowIfNull(svgDocument);
        ArgumentNullException.ThrowIfNull(options);

        if (!_writersByFormat.TryGetValue(options.OutputFormat, out IOutputWriter? writer))
            throw new ArgumentOutOfRangeException(nameof(options), $"No output writer registered for format '{options.OutputFormat}'.");

        writer.Write(svgDocument, options);
    }

    private static Dictionary<OutputFormat, IOutputWriter> BuildWriterMap(IEnumerable<IOutputWriter> writers)
    {
        ArgumentNullException.ThrowIfNull(writers);
        var map = new Dictionary<OutputFormat, IOutputWriter>();

        foreach (var writer in writers)
        {
            ArgumentNullException.ThrowIfNull(writer);
            if (!map.TryAdd(writer.Format, writer))
                throw new ArgumentException($"Duplicate output writer registered for format '{writer.Format}'.", nameof(writers));
        }

        return map;
    }
}