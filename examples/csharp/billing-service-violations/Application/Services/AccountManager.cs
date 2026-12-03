// expect: SOL002
// Two responsibilities in one class: customer accounts and outgoing email. They share no state.
using System.Collections.Generic;

namespace Billing.Application.Services;

public sealed class AccountManager
{
    private readonly Dictionary<string, string> _accounts = [];
    private readonly string _smtpHost = "localhost";

    public void Open(string id, string owner) => _accounts[id] = owner;

    public string Owner(string id) => _accounts[id];

    public string SendWelcome(string to) => $"{_smtpHost}: welcome {to}";

    public string SendGoodbye(string to) => $"{_smtpHost}: goodbye {to}";
}
