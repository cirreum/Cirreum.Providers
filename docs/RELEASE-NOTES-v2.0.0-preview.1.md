# Cirreum.Providers 2.0.0-preview.1 — the provider model on .NET 11

The first preview of Cirreum.Providers 2.0.0, the package's move to .NET 11.

## What's in this preview

**Targets `net11.0`.** `net10.0` applications stay on 1.x, which continues to be serviced.

**`ProviderType.Authorization` is removed.** No provider in the framework uses it. Entra, OIDC, ApiKey and
External are authentication providers, and authorization is part of the framework itself.

**No package dependencies.** The dependency injection abstractions are part of .NET 11.

## Compatibility

Breaking: see [MIGRATION-v2.md](MIGRATION-v2.md). This is a prerelease; the 2.0.0 surface may still change
before GA.

## See also

- [MIGRATION-v2.md](MIGRATION-v2.md)
- [CHANGELOG.md](CHANGELOG.md) — `[Unreleased]` collects every 2.0.0 change across the previews.
