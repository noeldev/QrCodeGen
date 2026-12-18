// SPDX-License-Identifier: GPL-3.0-or-later
// Copyright (C) 2026 Noël Danjou

using QrCodeGen.Payloads;

namespace QrCodeGen.Cli;

public sealed class VCardPayloadOptionParser : IPayloadOptionParser
{
    public PayloadFormat Format => PayloadFormat.VCard;
    public string PrimarySwitch => "--vcard";

    public IPayloadData Parse(OptionReader reader)
    {
        ArgumentNullException.ThrowIfNull(reader);

        string? fullName = null;
        string? organization = null;
        string? phone = null;
        string? email = null;
        string? url = null;

        while (reader.HasMore)
        {
            switch (reader.Current)
            {
                case "--name" or "--fn" or "-n":
                    fullName = reader.ReadValue();
                    break;
                case "--org" or "--company" or "-c":
                    organization = reader.ReadValue();
                    break;
                case "--tel" or "--phone" or "-t":
                    phone = reader.ReadValue();
                    break;
                case "--email" or "--mail" or "-e":
                    email = reader.ReadValue();
                    break;
                case "--url" or "--web" or "-u":
                    url = reader.ReadValue();
                    break;
                default:
                    return new VCardPayloadData(fullName, organization, phone, email, url);
            }
        }

        return new VCardPayloadData(fullName, organization, phone, email, url);
    }

    public string GetHelpText()
    {
        string param = $"{PrimarySwitch} [fields...]";
        return $"  {param,-32} Encode vCard contact ([--name|-n], [--org|-c], [--tel|-t], [--email|-e], [--url|-u]).";
    }
}