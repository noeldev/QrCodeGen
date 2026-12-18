// SPDX-License-Identifier: GPL-3.0-or-later
// Copyright (C) 2026 Noël Danjou

using System.Text;

namespace QrCodeGen.Payloads;

public sealed class UrlPayloadFormatter : IPayloadFormatter
{
    public PayloadFormat Format => PayloadFormat.Url;
    public string DefaultFilePrefix => "url";

    public string FormatPayload(IPayloadData payload)
    {
        ArgumentNullException.ThrowIfNull(payload);

        if (payload is not UrlPayloadData urlData)
        {
            throw new ArgumentException(
                $"Expected '{nameof(UrlPayloadData)}' for format '{Format}', but received '{payload.GetType().Name}'.",
                nameof(payload));
        }

        if (string.IsNullOrWhiteSpace(urlData.Url))
            throw new ArgumentException("URL payload cannot be empty.");

        if (!Uri.TryCreate(urlData.Url.Trim(), UriKind.Absolute, out Uri? uri) ||
            (uri.Scheme != Uri.UriSchemeHttp && uri.Scheme != Uri.UriSchemeHttps))
        {
            throw new ArgumentException($"Invalid HTTP/HTTPS URL '{urlData.Url}'.");
        }

        if (urlData.QueryParameters.Count == 0)
            return uri.ToString();

        var uriBuilder = new UriBuilder(uri);
        var queryBuilder = new StringBuilder(uriBuilder.Query.TrimStart('?'));

        foreach (var (key, value) in urlData.QueryParameters)
        {
            if (queryBuilder.Length > 0)
                queryBuilder.Append('&');

            queryBuilder.Append(Uri.EscapeDataString(key));
            queryBuilder.Append('=');
            queryBuilder.Append(Uri.EscapeDataString(value));
        }

        uriBuilder.Query = queryBuilder.ToString();
        return uriBuilder.Uri.ToString();
    }
}