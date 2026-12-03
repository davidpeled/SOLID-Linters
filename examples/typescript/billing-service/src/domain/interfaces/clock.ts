/** Port: the current time, so the domain never reads the system clock itself. */
export interface IClock {
  now(): Date;
}
