# QrCodeGen

[![.NET](https://img.shields.io/badge/.NET-11.0-512BD4?logo=dotnet)](https://dotnet.microsoft.com/)
[![SVG](https://img.shields.io/badge/Output-SVG-FFB13B?logo=svg)](https://www.w3.org/TR/SVG2/)
[![License: GPL-3.0](https://img.shields.io/badge/License-GPL%203.0-yellow.svg)](https://www.gnu.org/licenses/gpl-3.0)

A .NET console utility that generates optimized vector SVG QR codes (or PNG exports) with an optional embedded vector SVG logo and mutually exclusive payload modes.

## Features

- Optimized SVG output: merges consecutive horizontal dark modules into a single `<path>` element with `shape-rendering="crispEdges"` and integer grid coordinates.
- Optional PNG export: renders the generated vector SVG to PNG (automatically inferred from `.png` output paths or via `-f png`, with configurable pixel size).
- Optional vector logo embedding: embeds a source SVG logo directly as a centered `<g>` group, carving out a symmetrical center module area and using high error correction (`ECC.High`) when a logo is present.
- Mutually exclusive payload types: select one payload type (`--raw`, `--url`, `--vcard`, or `--wifi`), each handled by a dedicated option parser and payload formatter.

## Project Structure

```
README.md
QrCodeGen/
  QrCodeGen.slnx
  QrCodeGen/
    QrCodeGen.csproj
    Program.cs
    Cli/
    Configuration/
    Matrix/
    Payloads/
    Svg/
    Writers/
```

## Build & Run

From the repository root:

dotnet restore
dotnet build

Run via `dotnet run --project QrCodeGen\QrCodeGen.csproj -- <arguments>`.

## CLI Reference

### Mutually Exclusive Payload Types (choose one)

- `--raw <value>`: Encodes raw text as-is.
- `--url <url> [-p key=value]...`: Encodes a URL (such as `https://example.com/`) and appends optional query parameters.
- `--vcard [fields...]`: Encodes a vCard 3.0 contact (`--name`, `--org`, `--phone`, `--email`, `--url`).
- `--wifi [fields...]`: Encodes Wi-Fi network credentials (`--ssid`, `--password`, `--encryption`, `--wifi-hidden`).

### Output & Rendering Options

- `-o, --output <path>`: Output file path (optional; defaults to `<type>-qr-code.svg` or .png).
- `-f, --format <svg|png>`: Explicit output format (default: `svg`).
- `-s, --size <int>`: Width and height in pixels, according to the output format:
  - PNG: size of the image (default: `1024`).
  - SVG: `width` and `height` written on the SVG root. Without it, the SVG only has its `viewBox` and scales to its container; set it when a tool reads the size of the file, such as the image processing of a static site generator.
- `-l, --logo <path.svg>`: Optional vector logo SVG file path.
- `-q, --quiet-zone <int>`: Quiet zone margin in modules (default: `4`).
- `-r, --logo-ratio <double>`: Logo width ratio relative to QR matrix width when `--logo` is provided (default: `0.28`, max `0.35`).
- `-c, --clearance <int>`: Safety margin in modules between the logo and dark modules (default: `1`).
- `--fg <color>`: QR matrix color (default: `#000`).
- `--bg <color>`: Background color or `none` for transparent background (default: `#fff`).

## Examples

### 1. Simple URL with embedded SVG logo

```
dotnet run --project QrCodeGen\QrCodeGen.csproj -- --url "https://example.com/" --logo "path/to/logo.svg" --output "qr-url.svg"
```

### 2. URL with query parameters

```
dotnet run --project QrCodeGen\QrCodeGen.csproj -- --url "https://example.com/" -p "utm_source=print" -p "campaign=launch" --output "qr-url-params.svg"
```

### 3. Raw text without logo

```
dotnet run --project QrCodeGen\QrCodeGen.csproj -- --raw "INV-2026-0042" --output "qr-raw.svg"
```

### 4. vCard contact

```
dotnet run --project QrCodeGen\QrCodeGen.csproj -- --vcard --name "John Doe" --org "Example, Inc." --phone "+1 123 456 7890" --email "john.doe@example.com" --url "https://example.com/"
```

### 5. Wi-Fi credentials

```
dotnet run --project QrCodeGen\QrCodeGen.csproj -- --wifi --ssid "GuestNetwork" --password "MySecretPassword" --encryption "WPA"
```

### 6. PNG export with custom pixel size and clearance

```
dotnet run --project QrCodeGen\QrCodeGen.csproj -- --url "https://example.com/" --logo "path/to/logo.svg" -f png -s 2048 -c 2
```
