// SPDX-License-Identifier: GPL-3.0-or-later
// Copyright (C) 2026 Noël Danjou

using System.Globalization;
using System.Text;

namespace QrCodeGen.Payloads;

public sealed class EpcPayloadFormatter : IPayloadFormatter
{
    private const int MaxPayloadBytes = 331;
    private const decimal MinAmount = 0.01m;
    private const decimal MaxAmount = 999999999.99m;

    public PayloadFormat Format => PayloadFormat.Epc;
    public string DefaultFilePrefix => "epc";

    public string FormatPayload(IPayloadData payload)
    {
        ArgumentNullException.ThrowIfNull(payload);

        if (payload is not EpcPayloadData epc)
        {
            throw new ArgumentException(
                $"Expected '{nameof(EpcPayloadData)}' for format '{Format}', but received '{payload.GetType().Name}'.",
                nameof(payload));
        }

        string version = string.IsNullOrWhiteSpace(epc.Version) ? "002" : epc.Version.Trim();
        if (version is not ("001" or "002"))
            throw new ArgumentException($"Unsupported EPC version '{version}'. Expected '001' or '002'.");

        if (string.IsNullOrWhiteSpace(epc.BeneficiaryName))
            throw new ArgumentException("Option '--beneficiary' (or '--name' / '-n') is required for '--epc'.");

        string beneficiary = epc.BeneficiaryName.Trim();
        if (beneficiary.Length > 70)
            throw new ArgumentException("EPC beneficiary name cannot exceed 70 characters.");

        if (string.IsNullOrWhiteSpace(epc.Iban))
            throw new ArgumentException("Option '--iban' (or '-a') is required for '--epc'.");

        string iban = epc.Iban.Replace(" ", string.Empty).ToUpperInvariant();
        if (iban.Length is < 5 or > 34)
            throw new ArgumentException("EPC IBAN length must be between 5 and 34 characters.");

        string bic = (epc.Bic ?? string.Empty).Replace(" ", string.Empty).ToUpperInvariant();
        if (version == "001" && string.IsNullOrEmpty(bic))
            throw new ArgumentException("Option '--bic' (or '-b') is required when EPC version is '001'.");

        if (!string.IsNullOrEmpty(bic) && bic.Length is not (8 or 11))
            throw new ArgumentException("EPC BIC must be 8 or 11 characters when provided.");

        string amountLine = string.Empty;
        if (epc.AmountEur.HasValue)
        {
            decimal amount = epc.AmountEur.Value;
            if (amount < MinAmount || amount > MaxAmount)
                throw new ArgumentOutOfRangeException(nameof(payload), $"EPC amount must be between {MinAmount} and {MaxAmount} EUR.");

            amountLine = string.Create(CultureInfo.InvariantCulture, $"EUR{amount:0.00}");
        }

        string purpose = (epc.Purpose ?? string.Empty).Trim().ToUpperInvariant();
        if (purpose.Length > 4)
            throw new ArgumentException("EPC purpose code cannot exceed 4 characters.");

        string structuredRef = (epc.StructuredReference ?? string.Empty).Trim();
        if (structuredRef.Length > 35)
            throw new ArgumentException("EPC structured reference cannot exceed 35 characters.");

        string remittanceText = (epc.RemittanceText ?? string.Empty).Trim();
        if (remittanceText.Length > 140)
            throw new ArgumentException("EPC remittance text cannot exceed 140 characters.");

        if (!string.IsNullOrEmpty(structuredRef) && !string.IsNullOrEmpty(remittanceText))
            throw new ArgumentException("EPC payload cannot specify both '--ref' ('-e') and '--remittance' ('--text' / '-t') simultaneously.");

        string info = (epc.Information ?? string.Empty).Trim();
        if (info.Length > 70)
            throw new ArgumentException("EPC information field cannot exceed 70 characters.");

        string[] lines =
        [
            "BCD",
            version,
            "1",
            "SCT",
            bic,
            beneficiary,
            iban,
            amountLine,
            purpose,
            structuredRef,
            remittanceText,
            info
        ];

        int lastNonEmptyIndex = lines.Length - 1;
        while (lastNonEmptyIndex > 6 && string.IsNullOrEmpty(lines[lastNonEmptyIndex]))
        {
            lastNonEmptyIndex--;
        }

        var sb = new StringBuilder();
        for (int i = 0; i <= lastNonEmptyIndex; i++)
        {
            if (i > 0)
                sb.Append('\n');
            sb.Append(lines[i]);
        }

        string formatted = sb.ToString();
        int byteCount = Encoding.UTF8.GetByteCount(formatted);
        if (byteCount > MaxPayloadBytes)
            throw new ArgumentException($"EPC payload size ({byteCount} bytes) exceeds the {MaxPayloadBytes}-byte EPC069-12 limit.");

        return formatted;
    }
}