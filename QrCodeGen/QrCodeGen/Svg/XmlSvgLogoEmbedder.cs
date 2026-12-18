// SPDX-License-Identifier: GPL-3.0-or-later
// Copyright (C) 2026 Noël Danjou

using System.Globalization;
using System.Xml.Linq;

namespace QrCodeGen.Svg;

public sealed class XmlSvgLogoEmbedder : ISvgLogoEmbedder
{
    private static readonly XNamespace SvgNs = "http://www.w3.org/2000/svg";

    public XElement CreateEmbeddedLogoGroup(string logoSvgPath, double targetX, double targetY, double targetSize)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(logoSvgPath);
        if (!File.Exists(logoSvgPath))
            throw new FileNotFoundException("Logo SVG file was not found.", logoSvgPath);

        var logoDoc = XDocument.Load(logoSvgPath);
        var root = logoDoc.Root ?? throw new InvalidOperationException("The logo SVG document has no root element.");

        var (vbX, vbY, vbWidth, vbHeight) = ParseViewBox(root);

        // Preserve aspect ratio by scaling against the largest dimension of the source viewBox.
        double maxDimension = Math.Max(vbWidth, vbHeight);
        double scale = targetSize / maxDimension;

        // Center the scaled logo inside the target bounding box.
        double scaledWidth = vbWidth * scale;
        double scaledHeight = vbHeight * scale;
        double offsetX = targetX + ((targetSize - scaledWidth) / 2.0) - (vbX * scale);
        double offsetY = targetY + ((targetSize - scaledHeight) / 2.0) - (vbY * scale);

        string transform = string.Create(
            CultureInfo.InvariantCulture,
            $"translate({offsetX:0.####} {offsetY:0.####}) scale({scale:0.######})");

        var logoGroup = new XElement(SvgNs + "g",
            new XAttribute("id", "brand-logo"),
            new XAttribute("transform", transform));

        // Copy graphical elements while skipping non-rendering metadata nodes.
        foreach (var node in root.Elements())
        {
            if (node.Name.Namespace == SvgNs && node.Name.LocalName is not ("metadata" or "title" or "desc"))
            {
                logoGroup.Add(new XElement(node));
            }
        }

        return logoGroup;
    }

    private static (double X, double Y, double Width, double Height) ParseViewBox(XElement svgRoot)
    {
        var viewBoxAttr = svgRoot.Attribute("viewBox")?.Value;
        if (!string.IsNullOrWhiteSpace(viewBoxAttr))
        {
            string[] parts = viewBoxAttr.Split([' ', ','], StringSplitOptions.RemoveEmptyEntries);
            if (parts.Length == 4 &&
                double.TryParse(parts[0], CultureInfo.InvariantCulture, out double x) &&
                double.TryParse(parts[1], CultureInfo.InvariantCulture, out double y) &&
                double.TryParse(parts[2], CultureInfo.InvariantCulture, out double w) &&
                double.TryParse(parts[3], CultureInfo.InvariantCulture, out double h) &&
                w > 0 && h > 0)
            {
                return (x, y, w, h);
            }
        }

        // Fallback to width/height attributes when viewBox is not defined.
        double width = ParseDimension(svgRoot.Attribute("width")?.Value);
        double height = ParseDimension(svgRoot.Attribute("height")?.Value);

        if (width > 0 && height > 0)
            return (0, 0, width, height);

        throw new InvalidOperationException("Unable to determine logo dimensions from viewBox or width/height attributes.");
    }

    private static double ParseDimension(string? value)
    {
        if (string.IsNullOrWhiteSpace(value))
            return 0;

        string numericPart = new([.. value.TakeWhile(c => char.IsAsciiDigit(c) || c == '.')]);
        return double.TryParse(numericPart, CultureInfo.InvariantCulture, out double result) ? result : 0;
    }
}