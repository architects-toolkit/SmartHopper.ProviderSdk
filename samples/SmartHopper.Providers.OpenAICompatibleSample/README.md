# OpenAI-compatible provider sample

A complete, multi-file reference provider for APIs using the OpenAI Chat Completions shape (`/chat/completions`, `messages`, `choices`, `tool_calls`, SSE streaming). It is intentionally small enough to copy, but covers the full SmartHopper provider lifecycle.

## File layout

- `OpenAICompatibleSampleProvider.cs` — singleton provider core, transport preparation, request encoding, response decoding, metrics.
- `OpenAICompatibleSampleProvider.Messages.cs` — conversion between SmartHopper interactions and OpenAI `messages`.
- `OpenAICompatibleSampleProvider.Streaming.cs` — server-sent-events streaming adapter using `AIProviderStreamingAdapter`.
- `OpenAICompatibleSampleProvider.Batch.cs` — `IAIBatchProvider` implementation and shared OpenAI-style batch result parsing.
- `OpenAICompatibleSampleProviderModels.cs` — static model capability catalogue.
- `OpenAICompatibleSampleProviderSettings.cs` — settings descriptors and validation, including the secret `ApiKey` descriptor.
- `OpenAICompatibleSampleProviderFactory.cs` — factory discovered by SmartHopper.
- `AssemblyInfo.cs` — required SDK compatibility metadata.
- `provider.manifest.json` — optional host-facing provider metadata copied beside the DLL.

## Wire assumptions

The sample posts JSON to `/chat/completions` with bearer authentication. The batch implementation follows OpenRouter's beta inline batch API (`api/beta/batches`, homogeneous endpoint/model, text-only items) and the shared OpenAI-style result shape (`custom_id`, `response`, `error`). OpenAI-compatible vendors differ in batch upload/download details; adapt only `OpenAICompatibleSampleProvider.Batch.cs` for the vendor-specific file API while keeping the SmartHopper batch contract unchanged.

The default base URL is OpenRouter, but `BaseUrl` can point at OpenAI, LiteLLM, vLLM, or another compatible endpoint. No real API key or endpoint is included.

## Build

From the SDK repository root after building the SDK package:

```powershell
cd samples/SmartHopper.Providers.OpenAICompatibleSample
dotnet restore --configfile NuGet.config
dotnet build --configuration Release --no-restore
```

The output assembly is `SmartHopper.Providers.OpenAICompatibleSample.dll`, matching SmartHopper's provider discovery pattern.
