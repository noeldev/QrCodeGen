// SPDX-License-Identifier: GPL-3.0-or-later
// Copyright (C) 2026 Noël Danjou

using System.Reflection;

namespace QrCodeGen.Cli;

// Prints the startup banner using assembly metadata from the project file.
public static class Banner
{
    public static void Print()
    {
        var assembly = Assembly.GetEntryAssembly() ?? Assembly.GetExecutingAssembly();
        var name = assembly.GetName();

        string product = assembly.GetCustomAttribute<AssemblyProductAttribute>()?.Product
            ?? name.Name
            ?? "QrCodeGen";
        string version = name.Version?.ToString(3) ?? "1.0.0";
        string? description = assembly.GetCustomAttribute<AssemblyDescriptionAttribute>()?.Description;
        string? copyright = assembly.GetCustomAttribute<AssemblyCopyrightAttribute>()?.Copyright;

        Console.WriteLine($"{product} v{version}");
        if (!string.IsNullOrWhiteSpace(description))
        {
            Console.WriteLine(description);
        }
        if (!string.IsNullOrWhiteSpace(copyright))
        {
            Console.WriteLine(copyright);
        }

        Console.WriteLine();
    }
}