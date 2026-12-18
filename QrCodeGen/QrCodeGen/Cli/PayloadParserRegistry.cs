// SPDX-License-Identifier: GPL-3.0-or-later
// Copyright (C) 2026 Noël Danjou

namespace QrCodeGen.Cli;

public static class PayloadParserRegistry
{
    public static IReadOnlyList<IPayloadOptionParser> CreateDefaultParsers() =>
    [
        new RawPayloadOptionParser(),
        new UrlPayloadOptionParser(),
        new VCardPayloadOptionParser(),
        new WiFiPayloadOptionParser(),
        new EpcPayloadOptionParser()
    ];
}
