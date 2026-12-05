// expect: solid-principles/no-magic-strings
// "card", "bank" and "paid" are spelled out wherever they are tested; a typo compiles. Name them in one place.
export function queueFor(method: string, status: string): string {
  if (status === "paid") return "archive";
  switch (method) {
    case "card":
      return "card-settlement";
    case "bank":
      return "bank-settlement";
    default:
      return "manual-review";
  }
}
