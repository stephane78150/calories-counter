# Rich domain model behind services and repositories

We use a rich domain model in the DDD sense: 
- aggregate root (with rich domain methods)
- and value objects (that rejects invalid values from a domain perspective in the constructor or setters)

## Consequences

- EF Core maps the domain classes directly; mapping configuration stays with the repository.
- The layers are folders in the single application project, so the dependency direction is a convention.
- An invalid value is rejected with a French message and nothing is saved; it is never silently adjusted.
- Services are tested with substituted repositories and the domain directly. 
