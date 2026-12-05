// expect: solid-principles/no-magic-numbers
// What is 14, 0.02 or 50? A change of policy means finding every copy. Name them once, or read them from settings.
export function lateFee(amount: number, daysLate: number): number {
  if (daysLate <= 14) return 0;
  return Math.min(amount * 0.02 * Math.floor(daysLate / 30), 50);
}
