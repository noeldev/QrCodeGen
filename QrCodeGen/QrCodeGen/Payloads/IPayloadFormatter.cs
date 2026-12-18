// SPDX-License-Identifier: GPL-3.0-or-later
// Copyright (C) 2026 Noël Danjou

namespace QrCodeGen.Payloads;

public interface IPayloadFormatter
{
    string DefaultFilePrefix { get; }
    PayloadFormat Format { get; }

    string FormatPayload(IPayloadData payload);
}