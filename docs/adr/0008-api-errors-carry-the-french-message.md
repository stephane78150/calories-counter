# API errors answer with the French message in a JSON body

A value the domain rejects (a quantity out of range, an unknown food) is answered with HTTP 400, and a broken reference file (`foods.yaml`, `exercise_rates.yaml`) with HTTP 500. Both bodies are `{ "message": "..." }`, where the message is the French text the domain or the reference reader wrote. A request whose shape is wrong (a bad date, a missing field, an unknown meal) gets 400 with the same body, the message written by the controller. A missing or expired session still gets a bare 401, as ADR 0004 sets.

The SPA reads `message` and shows it next to the field or the form concerned.

## Consequences

- A `Controller` only writes the message for the shape errors it checks itself; domain and reference messages are passed through by one exception filter (`ApiErrorFilter`), so no controller translates them.
- A rejected value saves nothing (ADR 0002), and a broken reference file does not hide a recorded Day: reading a Day never reads the foods.
- The error body is a contract between the API and the SPA: changing `message` means changing both.
