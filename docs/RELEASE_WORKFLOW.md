# Branching and Release Workflow

This repository uses the ghjson-dotnet branching and release automation, adapted for the single `SmartHopper.ProviderSdk` NuGet package.

## Branch model

| Branch pattern | Lifetime | Purpose |
| --- | --- | --- |
| `main` | Permanent | Integration branch. Carries a dated development version (`X.Y.Z-dev.YYMMDD`) between releases. |
| `release/X.Y` | Temporary | Stabilization/maintenance line for the `X.Y` series. |
| `release-prep/<version>` | Ephemeral | Automation branch containing release metadata changes. Merging it triggers tagging. |
| `hotfix/<X.Y.Z>-<slug>` | Ephemeral | Fix branch cut from a stable release tag. |
| `backport/*` | Ephemeral | Automation branches used to return release-line fixes to `main`. |
| `feature/*`, `fix/*`, `chore/*`, `docs/*` | Ephemeral | Normal topic branches. |

## Versioning

- The canonical package version is `Directory.Build.props` → `<Version>`.
- `tools/Change-SolutionVersion.ps1` is the single local writer for versions, README badges, and the changelog header.
- Development versions on `main` are dated: `X.Y.Z-dev.YYMMDD`.
- Prerelease stages use sequenced suffixes: `X.Y.Z-alpha.N`, `-beta.N`, `-rc.N`.
- Release tags are bare versions, for example `1.0.0` or `1.1.0-beta.1`.

The NuGet package version is independent from the SmartHopper application version. The provider contract compatibility version remains the assembly-level `SmartHopperProviderSdkVersion` metadata and follows SemVer. `AssemblyVersion` is pinned to `<major>.0.0.0` for binary compatibility across non-breaking minor/patch releases; update it only together with a breaking contract major.

## Workflow map

### Checks

| Workflow | Trigger | Purpose |
| --- | --- | --- |
| `ci.yml` | Push/PR/merge queue/dispatch | Restore, strong-named Release build, tests, coverage, and sample-provider package smoke test. |
| `headers-pr-check.yml` | PR/merge queue/dispatch | MIT license-header validation. |
| `pr-version-validation.yml` | PR/merge queue/dispatch | Version progression and released-version reuse guard. |

### Release pipeline

| Workflow | Trigger | Purpose |
| --- | --- | --- |
| `release-1-prepare.yml` | Manual | Computes the release version, updates metadata/changelog/badges, and opens a `release-prep/<version>` PR. |
| `release-2-tag-on-merge.yml` | `release-prep/*` PR merged | Creates the annotated tag, drafts the GitHub Release, and opens the post-release development-version bump PR. |
| `release-3-build.yml` | Release published | Builds, tests, signs, packs, and attaches `.nupkg`/`.snupkg` assets to the release. |
| `publish-nuget.yml` | Manual | Downloads release assets and pushes them to nuget.org through OIDC trusted publishing. |

### Maintenance and stabilization

The copied ghjson-dotnet automation also includes:

- `stabilization-1-start.yml` and `stabilization-3-complete.yml` for release lines.
- `hotfix-1-start.yml` and `hotfix-2-release.yml` for hotfix branches.
- `version-bump.yml` for manual version/stage bump PRs.
- `chore-version-sync.yml` for development-date and README badge maintenance.
- `headers-milestone-pr.yml` for license-header normalization.
- Branch cleanup workflows.

## Required repository configuration

- `NUGET_USERNAME` secret for NuGet trusted publishing.
- `SIGNING_SNK_BASE64` secret for official strong-named release assemblies. Use a stable SDK-specific key backed up outside GitHub; it does not need to match the SmartHopper host key.
- `STABILITY_PAT_TOKEN` secret with `repo` and `workflow` scopes for release branches/tags that contain workflow files.
- Optional `SMARTHOPPER_SDK_BOT_NAME` / `SMARTHOPPER_SDK_BOT_EMAIL` variables for automation commits.
- nuget.org Trusted Publishing policy targeting this repository and `publish-nuget.yml`.

See [NuGet Publishing](./NUGET-PUBLISHING.md) for the publication-specific setup.

## Typical flow

```text
Normal change:  topic ──PR──> main
Release:        release-1 → release-prep PR ──merge──> main
                release-2 → tag + draft release + dev-bump PR
                publish draft → release-3 attaches NuGet packages
                publish-nuget.yml → nuget.org
```
