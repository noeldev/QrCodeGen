// SPDX-License-Identifier: GPL-3.0-or-later
// Copyright (C) 2026 Noël Danjou

using QrCodeGen.Payloads;

namespace QrCodeGen.Cli;

public sealed class UrlPayloadOptionParser : IPayloadOptionParser
{
    public PayloadFormat Format => PayloadFormat.Url;
    public string PrimarySwitch => "--url";

    public IPayloadData Parse(OptionReader reader)
    {
        ArgumentNullException.ThrowIfNull(reader);

        if (!reader.HasMore || reader.Current.StartsWith('-'))
            throw new ArgumentException($"Option '{PrimarySwitch}' requires a non-empty URL.");

        string url = reader.Current;
        reader.Skip();

        var queryParameters = new Dictionary<string, string>(StringComparer.Ordinal);

        while (reader.HasMore)
        {
            switch (reader.Current)
            {
                case "--param" or "-p":
                    string rawParam = reader.ReadValue();
                    int separatorIndex = rawParam.IndexOf('=');
                    if (separatorIndex <= 0)
                        throw new ArgumentException($"Invalid query parameter '{rawParam}' for '--param' ('-p'). Expected 'key=value'.");

                    string key = rawParam[..separatorIndex];
                    string value = rawParam[(separatorIndex + 1)..];
                    queryParameters[key] = value;
                    break;

                default:
                    return new UrlPayloadData(url, queryParameters);
            }
        }

        return new UrlPayloadData(url, queryParameters);
    }

    public string GetHelpText()
    {
        string param = $"{PrimarySwitch} <url> [--param|-p k=v...]";
        return $"  {param,-32} Encode a URL with optional query parameters.";
    }
}