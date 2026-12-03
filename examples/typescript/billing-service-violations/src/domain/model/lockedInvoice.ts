// expect: solid-principles/no-unsupported-override
// Code written against Invoice calls addLine(); a LockedInvoice breaks it.
class Invoice {
  readonly lines: string[] = [];

  addLine(line: string): void {
    this.lines.push(line);
  }
}

export class LockedInvoice extends Invoice {
  override addLine(_line: string): void {
    throw new Error("Adding lines is not supported on a locked invoice");
  }
}
