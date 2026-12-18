// SPDX-License-Identifier: GPL-3.0-or-later
// Copyright (C) 2026 Noël Danjou

using System.Globalization;
using QrCodeGen.Payloads;

namespace QrCodeGen.Cli;

public sealed class EpcPayloadOptionParser : IPayloadOptionParser
{
    public PayloadFormat Format => PayloadFormat.Epc;
    public string PrimarySwitch => "--epc";

    public IPayloadData Parse(OptionReader reader)
    {
        ArgumentNullException.ThrowIfNull(reader);

        var data = new EpcPayloadData();

        while (reader.HasMore)
        {
            string option = reader.Current;

            switch (option)
            {
                case "--epc-version" or "-v":
                    data = data with { Version = reader.ReadValue() };
                    break;

                case "--bic" or "-b":
                    data = data with { Bic = reader.ReadValue() };
                    break;

                case "--beneficiary" or "--name" or "-n":
                    data = data with { BeneficiaryName = reader.ReadValue() };
                    break;

                case "--iban" or "-a":
                    data = data with { Iban = reader.ReadValue() };
                    break;

                case "--amount" or "-m":
                    string rawAmount = reader.ReadValue();
                    if (!decimal.TryParse(rawAmount, NumberStyles.Number, CultureInfo.InvariantCulture, out decimal amount))
                        throw new ArgumentException($"Invalid decimal amount '{rawAmount}' for '{option}'.");
                    data = data with { AmountEur = amount };
                    break;

                case "--purpose" or "-p":
                    data = data with { Purpose = reader.ReadValue() };
                    break;

                case "--ref" or "-e":
                    data = data with { StructuredReference = reader.ReadValue() };
                    break;

                case "--remittance" or "--text" or "-t":
                    data = data with { RemittanceText = reader.ReadValue() };
                    break;

                case "--info" or "-i":
                    data = data with { Information = reader.ReadValue() };
                    break;

                default:
                    // Stop consuming EPC options and hand control back to CliArgumentsParser.
                    return data;
            }
        }

        return data;
    }

    public string GetHelpText()
    {
        string param = $"{PrimarySwitch} [fields...]";
        return $"  {param,-32} Encode EPC069-12 SEPA transfer (--beneficiary/--name/-n, --iban/-a, [--bic/-b], [--amount/-m], [--ref/-e|--remittance/--text/-t], [--purpose/-p], [--info/-i], [--epc-version/-v]).";
    }
}