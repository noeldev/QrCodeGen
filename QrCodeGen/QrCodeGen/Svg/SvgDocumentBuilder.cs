// SPDX-License-Identifier: GPL-3.0-or-later
// Copyright (C) 2026 Noël Danjou

using QrCodeGen.Configuration;
using QrCodeGen.Matrix;
using System.Globalization;
using System.Text;
using System.Xml.Linq;

namespace QrCodeGen.Svg;

public sealed class SvgDocumentBuilder(
    IMatrixGenerator matrixGenerator,
    ISvgLogoEmbedder logoEmbedder)
{
    private static readonly XNamespace SvgNs = "http://www.w3.org/2000/svg";

    public XDocument Build(GenerationOptions options)
    {
        ArgumentNullException.ThrowIfNull(options);
        if (options.QuietZoneModules < 0)
            throw new ArgumentOutOfRangeException(nameof(options), "Quiet zone cannot be negative.");

        bool hasLogo = !string.IsNullOrWhiteSpace(options.LogoSvgPath);

        var matrix = matrixGenerator.Generate(
            options.Content,
            hasLogo,
            options.LogoScaleRatio,
            options.LogoClearanceModules);

        int totalSize = matrix.Size + (options.QuietZoneModules * 2);

        // Build a single path combining adjacent horizontal dark modules.
        string pathData = BuildOptimizedMatrixPath(matrix, options.QuietZoneModules);

        bool isTransparentBackground =
            string.IsNullOrWhiteSpace(options.BackgroundColor) ||
            options.BackgroundColor.Equals("none", StringComparison.OrdinalIgnoreCase);

        // Without a size, the SVG scales to its container; with one, it gets an intrinsic size.
        var svgRoot = new XElement(SvgNs + "svg",
            new XAttribute("xmlns", SvgNs.NamespaceName));
        if (options.SizePixels is int size)
        {
            svgRoot.Add(
                new XAttribute("width", size),
                new XAttribute("height", size));
        }
        svgRoot.Add(new XAttribute("viewBox", $"0 0 {totalSize} {totalSize}"));

        if (!isTransparentBackground)
        {
            svgRoot.Add(new XElement(SvgNs + "rect",
                new XAttribute("width", totalSize),
                new XAttribute("height", totalSize),
                new XAttribute("fill", options.BackgroundColor)));
        }

        svgRoot.Add(new XElement(SvgNs + "path",
            new XAttribute("id", "qr-matrix"),
            new XAttribute("fill", options.ForegroundColor),
            new XAttribute("shape-rendering", "crispEdges"),
            new XAttribute("d", pathData)));
        if (hasLogo)
        {
            double logoTargetSize = Math.Max(1.0, matrix.HoleSizeInModules - (options.LogoClearanceModules * 2));
            double logoTargetPos = options.QuietZoneModules + matrix.HoleStartIndex + options.LogoClearanceModules;

            var embeddedLogo = logoEmbedder.CreateEmbeddedLogoGroup(
                options.LogoSvgPath!,
                logoTargetPos,
                logoTargetPos,
                logoTargetSize);

            svgRoot.Add(embeddedLogo);
        }

        return new XDocument(new XDeclaration("1.0", "UTF-8", null), svgRoot);
    }

    private static string BuildOptimizedMatrixPath(MatrixResult matrix, int offset)
    {
        var sb = new StringBuilder(matrix.Size * matrix.Size * 4);

        for (int y = 0; y < matrix.Size; y++)
        {
            int x = 0;
            while (x < matrix.Size)
            {
                if (!matrix.Modules[x, y])
                {
                    x++;
                    continue;
                }

                // Merge consecutive dark modules on the same row into a single horizontal span.
                int runLength = 1;
                while (x + runLength < matrix.Size && matrix.Modules[x + runLength, y])
                {
                    runLength++;
                }

                sb.Append(CultureInfo.InvariantCulture, $"M{x + offset},{y + offset}h{runLength}v1h-{runLength}z");
                x += runLength;
            }
        }

        return sb.ToString();
    }
}
