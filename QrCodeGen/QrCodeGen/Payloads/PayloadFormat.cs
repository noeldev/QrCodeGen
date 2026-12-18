// SPDX-License-Identifier: GPL-3.0-or-later
// Copyright (C) 2026 Noël Danjou

namespace QrCodeGen.Payloads;

public enum PayloadFormat
{
    Raw,
    Url,
    VCard,
    WiFi,
    Epc
}

public interface IPayloadData
{
    PayloadFormat Format { get; }
}