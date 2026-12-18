// SPDX-License-Identifier: GPL-3.0-or-later
// Copyright (C) 2026 Noël Danjou

namespace QrCodeGen.Payloads;

public sealed record UrlPayloadData(
    string Url,
    IReadOnlyDictionary<string, string> QueryParameters) : IPayloadData
{
    public PayloadFormat Format => PayloadFormat.Url;
}