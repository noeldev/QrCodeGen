// SPDX-License-Identifier: GPL-3.0-or-later
// Copyright (C) 2026 Noël Danjou

using System.Text;

namespace QrCodeGen.Payloads;

public sealed class VCardPayloadFormatter : IPayloadFormatter
{
    public PayloadFormat Format => PayloadFormat.VCard;
    public string DefaultFilePrefix => "vcard";

    public string FormatPayload(IPayloadData payload)
    {
        ArgumentNullException.ThrowIfNull(payload);

        if (payload is not VCardPayloadData vcard)
        {
            throw new ArgumentException(
                $"Expected '{nameof(VCardPayloadData)}' for format '{Format}', but received '{payload.GetType().Name}'.",
                nameof(payload));
        }

        bool hasAnyField =
            !string.IsNullOrWhiteSpace(vcard.FullName) ||
            !string.IsNullOrWhiteSpace(vcard.Organization) ||
            !string.IsNullOrWhiteSpace(vcard.Phone) ||
            !string.IsNullOrWhiteSpace(vcard.Email) ||
            !string.IsNullOrWhiteSpace(vcard.Url);

        if (!hasAnyField)
            throw new ArgumentException("vCard payload requires at least one contact field.");

        var sb = new StringBuilder();
        sb.AppendLine("BEGIN:VCARD");
        sb.AppendLine("VERSION:3.0");

        if (!string.IsNullOrWhiteSpace(vcard.FullName))
        {
            string escapedName = EscapeValue(vcard.FullName.Trim());
            sb.AppendLine($"N:{escapedName};;;;");
            sb.AppendLine($"FN:{escapedName}");
        }

        if (!string.IsNullOrWhiteSpace(vcard.Organization))
            sb.AppendLine($"ORG:{EscapeValue(vcard.Organization.Trim())}");

        if (!string.IsNullOrWhiteSpace(vcard.Phone))
            sb.AppendLine($"TEL;TYPE=CELL:{EscapeValue(vcard.Phone.Trim())}");

        if (!string.IsNullOrWhiteSpace(vcard.Email))
            sb.AppendLine($"EMAIL:{EscapeValue(vcard.Email.Trim())}");

        if (!string.IsNullOrWhiteSpace(vcard.Url))
            sb.AppendLine($"URL:{EscapeValue(vcard.Url.Trim())}");

        sb.Append("END:VCARD");
        return sb.ToString();
    }

    private static string EscapeValue(string value) =>
        value
            .Replace("\\", "\\\\", StringComparison.Ordinal)
            .Replace(";", "\\;", StringComparison.Ordinal)
            .Replace(",", "\\,", StringComparison.Ordinal)
            .Replace("\r\n", "\\n", StringComparison.Ordinal)
            .Replace("\n", "\\n", StringComparison.Ordinal);
}