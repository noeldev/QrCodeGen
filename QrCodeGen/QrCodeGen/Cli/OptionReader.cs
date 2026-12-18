// SPDX-License-Identifier: GPL-3.0-or-later
// Copyright (C) 2026 Noël Danjou

namespace QrCodeGen.Cli;

public sealed class OptionReader(string[] args, int startIndex = 0)
{
    private readonly string[] _args = args ?? throw new ArgumentNullException(nameof(args));

    public int Index { get; private set; } = startIndex;

    public bool HasMore => Index < _args.Length;

    public string Current => _args[Index];

    public void Skip()
    {
        if (!HasMore)
            throw new InvalidOperationException("No more arguments to skip.");

        Index++;
    }

    public string ReadValue()
    {
        string option = Current;
        int valueIndex = Index + 1;
        if (valueIndex >= _args.Length)
            throw new ArgumentException($"Missing value for option '{option}'.");

        string value = _args[valueIndex];
        Index += 2;
        return value;
    }
}