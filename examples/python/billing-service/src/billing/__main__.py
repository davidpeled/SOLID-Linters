from .bootstrap.composition_root import compose_application
from .presentation.billing_controller import IssueRequest, LineRequest

CONSULTING = LineRequest("Consulting", 3, 12_000)

controller = compose_application()
controller.issue(IssueRequest("inv-1", "EUR", (CONSULTING,)))
status, body = controller.pay("inv-1", "card")
print(status, body)
