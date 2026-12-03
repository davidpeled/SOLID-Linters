class PostgresInvoiceTable:
    def rows(self) -> list[tuple[str, int]]:
        return [("inv-1", 36_000)]
