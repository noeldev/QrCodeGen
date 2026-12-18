// SPDX-License-Identifier: GPL-3.0-or-later
// Copyright (C) 2026 Noël Danjou

namespace QrCodeGen.Writers;

public static class OutputWriterRegistry
{
    public static IReadOnlyList<IOutputWriter> CreateDefaultWriters() =>
    [
        new SvgOutputWriter(),
        new PngOutputWriter()
    ];
}