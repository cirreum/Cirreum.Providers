# Cirreum.Providers v1 → v2 Migration

## Why v2

v2 is the package's move to .NET 11. It also removes `Authorization` from the provider families. The
providers that used it prove who the caller is, so they moved to `Authentication`. Deciding what a caller
may do is part of the framework itself.

## Breaking Changes — Find/Replace Table

| Removed or changed | Replace with |
|---|---|
| `net10.0` | `net11.0`. A `net10.0` application stays on 1.x. |
| `ProviderType.Authorization` | `ProviderType.Authentication` for a provider that proves who the caller is. |

## New Capabilities

None.

## Migration Walkthrough

1. **Target `net11.0`** and use the .NET 11 SDK.
2. **Build.** The compiler finds any use of `ProviderType.Authorization`.
3. **Check appsettings.** `Cirreum:Authorization:Providers` is not read. Provider settings for ApiKey, Entra,
   External and OIDC belong under `Cirreum:Authentication:Providers`. Other settings under
   `Cirreum:Authorization`, such as `Grants`, are not provider settings and do not change.

## What Didn't Change

- The names and numeric values of the other `ProviderType` members, and the configuration paths built
  from them.
- `ProviderContext` and `ProviderRuntimeType`.
- `IProviderRegistrar`, the settings interfaces, `CredentialMode` and `CredentialSettings`.

## Downstream Package Impact

`Cirreum.AuthenticationProvider`, `Cirreum.IdentityProvider`, `Cirreum.SecretsProvider` and
`Cirreum.ServiceProvider` move to `net11.0` with their own majors. None of them uses the removed member.
