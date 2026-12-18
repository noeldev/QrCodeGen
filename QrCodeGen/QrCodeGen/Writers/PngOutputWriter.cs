// SPDX-License-Identifier: GPL-3.0-or-later
// Copyright (C) 2026 Noël Danjou

using QrCodeGen.Configuration;
using System.Xml.Linq;
using SkiaSharp;
using Svg.Skia;

namespace QrCodeGen.Writers;

public sealed class PngOutputWriter : IOutputWriter
{
    public OutputFormat Format => OutputFormat.Png;
    public string FileExtension => ".png";

    public void Write(XDocument svgDocument, GenerationOptions options)
    {
        ArgumentNullException.ThrowIfNull(svgDocument);
        ArgumentNullException.ThrowIfNull(options);

        if (options.PngSizePixels <= 0)
            throw new ArgumentOutOfRangeException(nameof(options), "PNG size in pixels must be greater than zero.");

        string? directory = Path.GetDirectoryName(Path.GetFullPath(options.OutputPath));
        if (!string.IsNullOrEmpty(directory))
            Directory.CreateDirectory(directory);

        using var svg = new SKSvg();
        svg.FromSvg(svgDocument.ToString(SaveOptions.DisableFormatting));

        SKPicture picture = svg.Picture
            ?? throw new InvalidOperationException("Failed to rasterize generated SVG document into a Skia picture.");

        float sourceWidth = picture.CullRect.Width;
        float sourceHeight = picture.CullRect.Height;
        if (sourceWidth <= 0 || sourceHeight <= 0)
            throw new InvalidOperationException("Generated SVG has invalid bounds for PNG rendering.");

        float scaleX = options.PngSizePixels / sourceWidth;
        float scaleY = options.PngSizePixels / sourceHeight;

        var imageInfo = new SKImageInfo(options.PngSizePixels, options.PngSizePixels, SKColorType.Rgba8888, SKAlphaType.Premul);
        using var surface = SKSurface.Create(imageInfo);
        SKCanvas canvas = surface.Canvas;
        canvas.Clear(SKColors.Transparent);
        canvas.Scale(scaleX, scaleY);
        canvas.DrawPicture(picture);
        canvas.Flush();

        using SKImage image = surface.Snapshot();
        using SKData data = image.Encode(SKEncodedImageFormat.Png, 100);
        using FileStream stream = File.Open(options.OutputPath, FileMode.Create, FileAccess.Write);
        data.SaveTo(stream);
    }
}