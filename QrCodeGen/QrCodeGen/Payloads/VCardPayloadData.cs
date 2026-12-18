// SPDX-License-Identifier: GPL-3.0-or-later
// Copyright (C) 2026 Noël Danjou

namespace QrCodeGen.Payloads;

public sealed record VCardPayloadData(
    string? FullName,
    string? Organization,
    string? Phone,
    string? Email,
    string? Url) : IPayloadData
{
    public PayloadFormat Format => PayloadFormat.VCard;
}