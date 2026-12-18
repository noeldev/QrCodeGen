// SPDX-License-Identifier: GPL-3.0-or-later
// Copyright (C) 2026 Noël Danjou

namespace QrCodeGen.Payloads;

public static class PayloadFormatterRegistry
{
    public static IReadOnlyList<IPayloadFormatter> CreateDefaultFormatters() =>
    [
        new RawPayloadFormatter(),
        new UrlPayloadFormatter(),
        new VCardPayloadFormatter(),
        new WiFiPayloadFormatter(),
        new EpcPayloadFormatter()
    ];

    public static IReadOnlyDictionary<PayloadFormat, IPayloadFormatter> CreateDefaultFormatterMap() =>
            CreateDefaultFormatters().ToDictionary(f => f.Format);
}