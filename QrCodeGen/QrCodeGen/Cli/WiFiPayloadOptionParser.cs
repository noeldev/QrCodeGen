// SPDX-License-Identifier: GPL-3.0-or-later
// Copyright (C) 2026 Noël Danjou

using QrCodeGen.Payloads;

namespace QrCodeGen.Cli;

public sealed class WiFiPayloadOptionParser : IPayloadOptionParser
{
    public PayloadFormat Format => PayloadFormat.WiFi;
    public string PrimarySwitch => "--wifi";

    public IPayloadData Parse(OptionReader reader)
    {
        ArgumentNullException.ThrowIfNull(reader);

        var data = new WiFiPayloadData(Ssid: null, Password: null);

        while (reader.HasMore)
        {
            switch (reader.Current)
            {
                case "--ssid" or "-s":
                    data = data with { Ssid = reader.ReadValue() };
                    break;
                case "--password" or "--pass" or "-p":
                    data = data with { Password = reader.ReadValue() };
                    break;
                case "--encryption" or "--auth" or "-e":
                    data = data with { Encryption = reader.ReadValue() };
                    break;
                case "--hidden" or "-h":
                    string rawHidden = reader.ReadValue();
                    if (!bool.TryParse(rawHidden, out bool isHidden))
                        throw new ArgumentException($"Invalid boolean '{rawHidden}' for '{reader.Current}'. Expected 'true' or 'false'.");
                    data = data with { Hidden = isHidden };
                    break;
                default:
                    return data;
            }
        }

        return data;
    }

    public string GetHelpText()
    {
        string param = $"{PrimarySwitch} [fields...]";
        return $"  {param,-32} Encode Wi-Fi credentials ([--ssid|-s], [--password|-p], [--encryption|-e WPA|WEP|nopass], [--hidden|-h true|false]).";
    }
}