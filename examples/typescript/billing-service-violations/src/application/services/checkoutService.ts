// expect: solid-principles/constructor-dependencies
import type { Collaborator } from "../../domain/interfaces/collaborator.ts";

export class CheckoutService {
  readonly #collaborators: Collaborator[];

  constructor(
    carts: Collaborator,
    payments: Collaborator,
    shipping: Collaborator,
    taxes: Collaborator,
    email: Collaborator,
    audit: Collaborator,
  ) {
    this.#collaborators = [carts, payments, shipping, taxes, email, audit];
  }

  size(): number {
    return this.#collaborators.length;
  }
}
