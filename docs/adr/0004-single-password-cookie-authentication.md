# Single-password authentication with a session cookie

The application has a single user and no user store: signing in takes only a password, read from the `CALORIES_COUNTER_PASSWORD` environment variable and defaulting to `local-test-only`. A successful sign-in sets an HttpOnly, SameSite=Strict session cookie. We chose a cookie over a JWT because the API and the SPA share one origin, and the SPA then never holds a token in JavaScript.

## Consequences

- The default password is public: it is only suitable for running the application locally.
- A request without a valid session gets a 401 response, never a redirect.
- SameSite=Strict is the protection against cross-site request forgery.
- The React app's pages are served without a session. Its route guard sends a visitor without a session to the sign-in page (ADR 0009).
