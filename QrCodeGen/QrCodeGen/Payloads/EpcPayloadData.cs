// SPDX-License-Identifier: GPL-3.0-or-later
// Copyright (C) 2026 Noël Danjou

namespace QrCodeGen.Payloads;

public sealed record EpcPayloadData(
    string Version = "002",
    string? Bic = null,
    string? BeneficiaryName = null,
    string? Iban = null,
    decimal? AmountEur = null,
    string? Purpose = null,
    string? StructuredReference = null,
    string? RemittanceText = null,
    string? Information = null) : IPayloadData
{
    public PayloadFormat Format => PayloadFormat.Epc;
}