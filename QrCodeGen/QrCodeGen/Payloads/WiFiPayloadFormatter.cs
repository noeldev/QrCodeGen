// SPDX-License-Identifier: GPL-3.0-or-later
// Copyright (C) 2026 Noël Danjou

using System.Text;

namespace QrCodeGen.Payloads;

public sealed class WiFiPayloadFormatter : IPayloadFormatter
{
    public PayloadFormat Format => PayloadFormat.WiFi;
    public string DefaultFilePrefix => "wifi";

    public string FormatPayload(IPayloadData payload)
    {
        ArgumentNullException.ThrowIfNull(payload);

        if (payload is not WiFiPayloadData wifi)
        {
            throw new ArgumentException(
                $"Expected '{nameof(WiFiPayloadData)}' for format '{Format}', but received '{payload.GetType().Name}'.",
                nameof(payload));
        }

        if (string.IsNullOrWhiteSpace(wifi.Ssid))
            throw new ArgumentException("Option '--ssid' (or '-s') is required for '--wifi'.");

        string encryption = string.IsNullOrWhiteSpace(wifi.Encryption)
            ? "WPA"
            : wifi.Encryption.Trim().ToUpperInvariant();

        if (encryption is "NONE" or "OPEN")
            encryption = "nopass";

        if (encryption is not ("WPA" or "WEP" or "nopass"))
            throw new ArgumentException($"Unsupported Wi-Fi encryption type '{wifi.Encryption}'. Expected WPA, WEP, or nopass.");

        if (encryption is not "nopass" && string.IsNullOrEmpty(wifi.Password))
            throw new ArgumentException($"Option '--password' (or '-p') is required when encryption is '{encryption}'.");

        var sb = new StringBuilder();
        sb.Append("WIFI:");
        sb.Append($"T:{encryption};");
        sb.Append($"S:{EscapeValue(wifi.Ssid)};");

        if (!string.IsNullOrEmpty(wifi.Password) && encryption is not "nopass")
            sb.Append($"P:{EscapeValue(wifi.Password)};");

        if (wifi.Hidden)
            sb.Append("H:true;");

        sb.Append(';');
        return sb.ToString();
    }

    private static string EscapeValue(string value) =>
        value
            .Replace("\\", "\\\\", StringComparison.Ordinal)
            .Replace(";", "\\;", StringComparison.Ordinal)
            .Replace(",", "\\,", StringComparison.Ordinal)
            .Replace("\"", "\\\"", StringComparison.Ordinal)
            .Replace(":", "\\:", StringComparison.Ordinal);
}