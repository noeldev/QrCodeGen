// SPDX-License-Identifier: GPL-3.0-or-later
// Copyright (C) 2026 Noël Danjou

namespace QrCodeGen.Configuration;

public sealed record GenerationOptions
{
    public required string Content { get; init; }
    public required string OutputPath { get; init; }

    /// <summary>Output file format (SVG by default, or PNG).</summary>
    public OutputFormat OutputFormat { get; init; } = OutputFormat.Svg;

    /// <summary>Width and height of a PNG image when SizePixels is null.</summary>
    public const int DefaultPngSizePixels = 1024;

    /// <summary>
    /// Width and height in pixels: of the PNG image (DefaultPngSizePixels when null), or written
    /// on the SVG root (none when null: the SVG then only has its viewBox and scales to its container).
    /// </summary>
    public int? SizePixels { get; init; }

    /// <summary>Optional path to the vector logo SVG file. When null or empty, no center cutout or logo is embedded.</summary>
    public string? LogoSvgPath { get; init; }

    /// <summary>Quiet zone width around the QR code measured in modules (ISO standard is 4).</summary>
    public int QuietZoneModules { get; init; } = 4;

    /// <summary>Ratio of the QR code width allocated to the center logo when a logo is provided.</summary>
    public double LogoScaleRatio { get; init; } = 0.28;

    /// <summary>Safety margin in modules kept clear between the logo bounds and dark modules.</summary>
    public int LogoClearanceModules { get; init; } = 1;

    public string ForegroundColor { get; init; } = "#000";
    public string BackgroundColor { get; init; } = "#fff";
}
