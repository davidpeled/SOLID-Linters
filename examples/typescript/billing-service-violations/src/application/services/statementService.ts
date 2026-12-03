// expect: solid-principles/class-size
// solid.config.json in this folder lowers the budget to 5 methods, so one more is a violation.
export class StatementService {
  #lines: string[] = [];

  header(title: string): void {
    this.#lines.push(`# ${title}`);
  }

  line(text: string): void {
    this.#lines.push(text);
  }

  blank(): void {
    this.#lines.push("");
  }

  total(amount: string): void {
    this.#lines.push(`Total: ${amount}`);
  }

  footer(): void {
    this.#lines.push("-- end --");
  }

  render(): string {
    return this.#lines.join("\n");
  }
}
