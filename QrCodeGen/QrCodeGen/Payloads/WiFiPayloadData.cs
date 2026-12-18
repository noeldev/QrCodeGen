// SPDX-License-Identifier: GPL-3.0-or-later
// Copyright (C) 2026 Noël Danjou

namespace QrCodeGen.Payloads;

public sealed record WiFiPayloadData(
    string? Ssid,
    string? Password,
    string Encryption = "WPA",
    bool Hidden = false) : IPayloadData
{
    public PayloadFormat Format => PayloadFormat.WiFi;
}