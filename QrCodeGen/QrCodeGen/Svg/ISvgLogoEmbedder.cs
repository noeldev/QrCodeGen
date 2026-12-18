// SPDX-License-Identifier: GPL-3.0-or-later
// Copyright (C) 2026 Noël Danjou

using System.Xml.Linq;

namespace QrCodeGen.Svg;

public interface ISvgLogoEmbedder
{
    XElement CreateEmbeddedLogoGroup(string logoSvgPath, double targetX, double targetY, double targetSize);
}