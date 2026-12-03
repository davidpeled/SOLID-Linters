// expect: SOL001
// solid.config.json in this example lowers the budget to 5 methods, so one more is a violation.
using System.Collections.Generic;

namespace Billing.Application.Services;

public sealed class StatementService
{
    private readonly List<string> _lines = [];

    public void Add(string line) => _lines.Add(line);

    public void Clear() => _lines.Clear();

    public int Count() => _lines.Count;

    public string First() => _lines[0];

    public string Last() => _lines[^1];

    public string Render() => string.Join("\n", _lines);
}
