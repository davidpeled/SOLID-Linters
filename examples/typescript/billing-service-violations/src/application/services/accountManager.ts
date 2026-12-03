// expect: solid-principles/class-cohesion
// Two responsibilities in one class: customer accounts and outgoing email. They share no state.
export class AccountManager {
  #accounts = new Map<string, string>();
  #smtpHost = "localhost";
  #sent: string[] = [];

  open(id: string, owner: string): void {
    this.#accounts.set(id, owner);
  }

  ownerOf(id: string): string | undefined {
    return this.#accounts.get(id);
  }

  sendEmail(to: string, body: string): void {
    this.#sent.push(`${this.#smtpHost} -> ${to}: ${body}`);
  }

  useSmtpHost(host: string): void {
    this.#smtpHost = host;
  }
}
