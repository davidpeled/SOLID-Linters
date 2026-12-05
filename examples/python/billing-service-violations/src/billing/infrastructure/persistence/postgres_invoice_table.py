SAMPLE_ROW = ("inv-1", 36_000)


class PostgresInvoiceTable:
    def rows(self) -> list[tuple[str, int]]:
        return [SAMPLE_ROW]
