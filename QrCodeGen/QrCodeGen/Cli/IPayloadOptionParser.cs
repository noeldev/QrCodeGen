// SPDX-License-Identifier: GPL-3.0-or-later
// Copyright (C) 2026 Noël Danjou

using QrCodeGen.Payloads;

namespace QrCodeGen.Cli;

public interface IPayloadOptionParser
{
    PayloadFormat Format { get; }
    string PrimarySwitch { get; }

    /// <summary>Parses payload-specific tokens starting immediately after the payload mode switch.</summary>
    IPayloadData Parse(OptionReader reader);

    string GetHelpText();
}