// SPDX-License-Identifier: GPL-3.0-or-later
// Copyright (C) 2026 Noël Danjou

namespace QrCodeGen.Payloads;

public sealed class RawPayloadFormatter : IPayloadFormatter
{
    public PayloadFormat Format => PayloadFormat.Raw;
    public string DefaultFilePrefix => "raw";

    public string FormatPayload(IPayloadData payload)
    {
        ArgumentNullException.ThrowIfNull(payload);

        if (payload is not RawPayloadData raw)
        {
            throw new ArgumentException(
                $"Expected '{nameof(RawPayloadData)}' for format '{Format}', but received '{payload.GetType().Name}'.",
                nameof(payload));
        }

        if (string.IsNullOrWhiteSpace(raw.Value))
            throw new ArgumentException("Raw payload value cannot be empty.");

        return raw.Value;
    }
}