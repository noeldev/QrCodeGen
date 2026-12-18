// SPDX-License-Identifier: GPL-3.0-or-later
// Copyright (C) 2026 Noël Danjou

using System.Xml.Linq;
using QrCodeGen.Configuration;

namespace QrCodeGen.Writers;

public interface IOutputWriter
{
    OutputFormat Format { get; }
    string FileExtension { get; }

    void Write(XDocument svgDocument, GenerationOptions options);
}