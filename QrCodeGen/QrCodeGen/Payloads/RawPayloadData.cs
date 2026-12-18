// SPDX-License-Identifier: GPL-3.0-or-later
// Copyright (C) 2026 Noël Danjou

namespace QrCodeGen.Payloads;

public sealed record RawPayloadData(string Value) : IPayloadData
{
    public PayloadFormat Format => PayloadFormat.Raw;
}