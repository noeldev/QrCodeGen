// SPDX-License-Identifier: GPL-3.0-or-later
// Copyright (C) 2026 Noël Danjou

using Net.Codecrete.QrCodeGenerator;

namespace QrCodeGen.Matrix;

public sealed class NayukiMatrixGenerator : IMatrixGenerator
{
    public MatrixResult Generate(string content, bool reserveCenterHole, double logoScaleRatio, int clearanceModules)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(content);
        if (reserveCenterHole && logoScaleRatio is <= 0 or > 0.35)
            throw new ArgumentOutOfRangeException(nameof(logoScaleRatio), "Logo scale ratio must be between 0 and 0.35 to preserve scannability.");
        if (clearanceModules < 0)
            throw new ArgumentOutOfRangeException(nameof(clearanceModules), "Clearance margin cannot be negative.");

        // Use high error correction when a logo cutout is enabled to tolerate removed modules.
        var ecc = reserveCenterHole ? QrCode.Ecc.High : QrCode.Ecc.Medium;
        var qr = QrCode.EncodeText(content, ecc);
        int size = qr.Size;

        int holeModules = 0;
        int holeStart = 0;
        int holeEnd = 0;

        if (reserveCenterHole)
        {
            // Enforce an odd hole dimension to match the odd QR matrix dimensions for exact centering.
            holeModules = (int)Math.Ceiling(size * logoScaleRatio) + (clearanceModules * 2);
            if (holeModules % 2 == 0)
                holeModules++;

            holeStart = (size - holeModules) / 2;
            holeEnd = holeStart + holeModules;
        }

        var modules = new bool[size, size];
        for (int y = 0; y < size; y++)
        {
            for (int x = 0; x < size; x++)
            {
                bool isInsideHole = reserveCenterHole &&
                                    x >= holeStart && x < holeEnd &&
                                    y >= holeStart && y < holeEnd;
                modules[x, y] = !isInsideHole && qr.GetModule(x, y);
            }
        }

        return new MatrixResult(size, modules, holeStart, holeModules);
    }
}