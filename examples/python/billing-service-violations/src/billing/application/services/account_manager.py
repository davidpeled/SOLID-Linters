# expect: SOL002
# Two responsibilities in one class: customer accounts and outgoing email. They share no state.
class AccountManager:
    def __init__(self) -> None:
        self._accounts: dict[str, str] = {}
        self._smtp_host = "localhost"

    def open(self, account_id: str, owner: str) -> None:
        self._accounts[account_id] = owner

    def owner(self, account_id: str) -> str:
        return self._accounts[account_id]

    def send_welcome(self, to: str) -> str:
        return f"{self._smtp_host}: welcome {to}"

    def send_goodbye(self, to: str) -> str:
        return f"{self._smtp_host}: goodbye {to}"
