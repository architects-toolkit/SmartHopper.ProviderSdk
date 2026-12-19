# SmartHopper.ProviderSdk

[![Package Version](https://img.shields.io/badge/version-1.0.0--dev.261218-brown?style=for-the-badge)](https://www.nuget.org/packages/SmartHopper.ProviderSdk)
[![Status](https://img.shields.io/badge/status-Unstable%20Development-brown?style=for-the-badge)](https://github.com/architects-toolkit/SmartHopper.ProviderSdk)
[![License](https://img.shields.io/badge/license-MIT-white?style=for-the-badge)](LICENSE)
[![Ask DeepWiki](https://deepwiki.com/badge.svg)](https://deepwiki.com/architects-toolkit/SmartHopper.ProviderSdk)

Stable, MIT-licensed SDK for building third-party AI providers for [SmartHopper](https://github.com/architects-toolkit/SmartHopper), Rhino, and Grasshopper.

Community providers built against this SDK can compile on a clean machine without the SmartHopper repository, produce a `SmartHopper.Providers.<Name>.dll`, and drop it into the SmartHopper provider folder.

```bash
dotnet add package SmartHopper.ProviderSdk
```

## What this package contains

- Provider contracts: `IAIProvider`, `IAIProviderFactory`, `IAIProviderSettings`, `IAIProviderModels`.
- Provider base classes: `AIProvider`, `AIProvider<T>`, `AIProviderSettings`, `AIProviderModels`, `AIProviderStreamingAdapter`.
- Request/response DTOs under `AICall.Core` and `AICall.Metrics`.
- Model capability and pricing metadata.
- Settings descriptors, validation types, streaming abstractions, logging contracts, and host-injected services.
- Compatibility metadata: `SmartHopperProviderSdkVersionAttribute`, `SmartHopperProviderIdAttribute`, `BuiltAgainstSdkAttribute`, and `MinHostSdkAttribute`.

## What this package does not contain

The SmartHopper host keeps ownership of provider discovery, trust verification, settings persistence, policy execution, tool registration, Rhino/Eto UI, WebChat, and user dialogs. Those host concerns are intentionally not part of this SDK.

## Target frameworks

- `net7.0-windows`
- `net7.0`

## Getting started

Use the minimal scaffold in [`samples/SmartHopper.Providers.Sample`](samples/SmartHopper.Providers.Sample), or copy one of the complete multi-file references: [`samples/SmartHopper.Providers.OpenAICompatibleSample`](samples/SmartHopper.Providers.OpenAICompatibleSample) for OpenAI Chat Completions-compatible APIs and [`samples/SmartHopper.Providers.CustomApiSample`](samples/SmartHopper.Providers.CustomApiSample) for non-OpenAI wire formats. A provider implements:

1. A class deriving from `AIProvider` or `AIProvider<T>`.
2. An `IAIProviderFactory` implementation.
3. An `IAIProviderSettings` implementation.
4. Assembly metadata declaring the SDK compatibility contract:

```csharp
[assembly: SmartHopper.ProviderSdk.Metadata.BuiltAgainstSdk("1.0.0")]
[assembly: SmartHopper.ProviderSdk.Metadata.MinHostSdk("1.0.0")]
[assembly: SmartHopper.ProviderSdk.Metadata.SmartHopperProviderId("my-provider")]
```

Build the provider as `SmartHopper.Providers.<Name>.dll`, then copy it next to `SmartHopper.Infrastructure.dll` or into the user-local SmartHopper provider folder. Community providers must be explicitly enabled and trusted in SmartHopper settings.

## License

This SDK is licensed under the [MIT License](LICENSE). The SmartHopper host remains LGPLv3; the permissive SDK license allows closed-source community providers to link against it without inheriting LGPL obligations on their own assemblies.
