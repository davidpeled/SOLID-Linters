import type { IClock } from "../../domain/interfaces/clock.ts";

export class SystemClock implements IClock {
  now(): Date {
    return new Date();
  }
}
