# expect: SOL011
# "card", "bank" and "paid" are spelled out wherever they are tested; a typo still runs. Name them in one place.
def queue_for(method: str, status: str) -> str:
    if status == "paid":
        return "archive"
    match method:
        case "card":
            return "card-settlement"
        case "bank":
            return "bank-settlement"
        case _:
            return "manual-review"
