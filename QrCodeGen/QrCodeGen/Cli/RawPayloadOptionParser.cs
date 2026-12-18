// SPDX-License-Identifier: GPL-3.0-or-later
// Copyright (C) 2026 Noël Danjou

using QrCodeGen.Payloads;

namespace QrCodeGen.Cli;

public sealed class RawPayloadOptionParser : IPayloadOptionParser
{
    public PayloadFormat Format => PayloadFormat.Raw;
    public string PrimarySwitch => "--raw";

    public IPayloadData Parse(OptionReader reader)
    {
        ArgumentNullException.ThrowIfNull(reader);

        if (!reader.HasMore || reader.Current.StartsWith('-'))
            throw new ArgumentException($"Option '{PrimarySwitch}' requires a non-empty value.");

        string value = reader.Current;
        reader.Skip();
        return new RawPayloadData(value);
    }

    public string GetHelpText()
    {
        string param = $"{PrimarySwitch} <value>";
        return $"  {param,-32} Encode raw text directly (mutually exclusive payload mode).";
    }
}