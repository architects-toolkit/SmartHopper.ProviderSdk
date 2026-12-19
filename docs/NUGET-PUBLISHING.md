# NuGet Publishing Guide

This repository follows the ghjson-dotnet release asset model for `SmartHopper.ProviderSdk`.

## Release flow

1. Run **Release 1 - Prepare Release** to open a `release-prep/<version>` PR.
2. Merge that PR. **Release 2 - Tag on Merge** creates the bare version tag, drafts the GitHub Release, and opens the post-release development-version bump PR.
3. Review and publish the draft release. **Release 3 - Build and Attach Release Assets** builds, tests, packs, signs, and attaches `SmartHopper.ProviderSdk.<version>.nupkg` and `.snupkg` files to the release.
4. Run **Publish to NuGet** (`publish-nuget.yml`) manually, optionally first with `dry_run=true`. The workflow downloads the `.nupkg` and `.snupkg` release assets and pushes them to nuget.org through OIDC trusted publishing.

The final NuGet push is intentionally a manual gate, matching ghjson-dotnet: release creation and package build are automated, while publication to the public package registry requires an explicit maintainer action.

## Required one-time configuration

### nuget.org trusted publishing policy

In nuget.org, add a Trusted Publishing policy with:

- **Repository owner**: `architects-toolkit`
- **Repository**: `SmartHopper.ProviderSdk`
- **Workflow file**: `publish-nuget.yml`
- **Environment**: empty unless the workflow is later bound to a GitHub environment

### GitHub repository secrets

- `NUGET_USERNAME` — nuget.org profile username used by trusted publishing.
- `SIGNING_SNK_BASE64` — Base64-encoded strong-name key dedicated to official `SmartHopper.ProviderSdk` release assemblies. It does not need to match the SmartHopper host key: host and provider assemblies keep their own strong-name identity and can reference an independently signed SDK assembly. Once the first SDK package is published, changing this key is binary-breaking for providers compiled against earlier SDK packages, so keep an offline backup of the `.snk`.
- `STABILITY_PAT_TOKEN` — classic PAT with `repo` and `workflow` scopes, required by the copied release automation when tags or branches contain workflow files.

Normal PR CI generates a temporary strong-name key when the signing secret is unavailable. Release builds must use the stable SDK-specific official key so package assembly identity remains stable across versions.

To create the SDK-specific key locally, run from the repository root on a Windows development machine:

```powershell
pwsh ./tools/Sign-StrongNames.ps1 -Generate
pwsh ./tools/Sign-StrongNames.ps1 -Export
```

Paste the exported Base64 text into the `SIGNING_SNK_BASE64` GitHub secret, store `signing.snk` in secure offline backup/password-manager storage, and never commit it. The local generated file is covered by `.gitignore`.

## Package

| Package | Target frameworks | Main dependency |
| --- | --- | --- |
| `SmartHopper.ProviderSdk` | `net7.0-windows`, `net7.0` | `Newtonsoft.Json` |

## Verification

After publishing, check:

- <https://www.nuget.org/packages/SmartHopper.ProviderSdk>
- `dotnet add package SmartHopper.ProviderSdk --version <version>` in the sample provider scaffold

NuGet indexing can take several minutes.
