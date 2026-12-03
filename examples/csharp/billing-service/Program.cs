using System;
using Billing.Bootstrap;
using Billing.Presentation;

var controller = CompositionRoot.Compose();
controller.Issue(new IssueRequest("inv-1", "EUR", [new LineRequest("Consulting", 3, 12_000)]));
var (status, body) = controller.Pay("inv-1", "card");
Console.WriteLine($"{status} {body}");
