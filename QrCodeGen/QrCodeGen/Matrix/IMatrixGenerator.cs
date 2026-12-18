// SPDX-License-Identifier: GPL-3.0-or-later
// Copyright (C) 2026 Noël Danjou

namespace QrCodeGen.Matrix;

public readonly record struct MatrixResult(
    int Size,
    bool[,] Modules,
    int HoleStartIndex,
    int HoleSizeInModules);

public interface IMatrixGenerator
{
    MatrixResult Generate(string content, bool reserveCenterHole, double logoScaleRatio, int clearanceModules);
}
