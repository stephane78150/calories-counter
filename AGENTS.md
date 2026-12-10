# AGENTS.md

## Language
Write everything in English: code, identifiers, routes, comments, commit messages, issues, pull requests and documentation.

Three things stay in French and are never translated:
- On-screen text: what the app shows to the user, and the text the acceptance tests quote.
- Food names.
- Gherkin feature files (`client-react/features/`), written in French as ADR 0005 sets. Their keywords and steps are French too.

Use French anywhere else only when the user specifically asks for it.

## Agent skills

### Issue tracker

Issues are tracked in this repo's GitHub Issues, using the `gh` CLI. See `docs/agents/issue-tracker.md`.

Close an issue as soon as the commit that delivers it is written. Do not wait for the code to be pushed or for a pull request to be merged. Comment on the issue with the commit hash when closing it.

When a review done by a sub-agent flag issues, fix the relevant issues without asking permission, amend the commit, and push when it's done

### Triage labels

The five default labels: `needs-triage`, `needs-info`, `ready-for-agent`, `ready-for-human`, `wontfix`. See `docs/agents/triage-labels.md`.

### Domain docs

Single-context: one `GLOSSARY.md` and `docs/adr/` at the repo root. See `docs/agents/domain.md`.

## Tests

Run the tests through the `test-runner` agent, never directly.

## Git workflow

Do not use pull requests. Rebase on `origin/main` and push directly to `main`.
