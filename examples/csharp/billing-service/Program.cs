using System;
using Billing.Bootstrap;
using Billing.Presentation;

const int ConsultingHours = 3;
const long HourlyRateCents = 12_000;

var controller = CompositionRoot.Compose();
controller.Issue(new IssueRequest("inv-1", "EUR", [new LineRequest("Consulting", ConsultingHours, HourlyRateCents)]));
var (status, body) = controller.Pay("inv-1", "card");
Console.WriteLine($"{status} {body}");
