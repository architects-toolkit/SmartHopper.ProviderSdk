# Custom non-OpenAI provider sample

A complete, multi-file reference provider for an API whose request/response shape is deliberately **not** OpenAI-compatible. Use it when most adaptation work is translating SmartHopper interactions into a provider-owned JSON contract.

## File layout

- `CustomApiSampleProvider.cs` — singleton provider core, transport preparation, custom payload encoding, custom response decoding, metrics.
- `CustomApiSampleProvider.Messages.cs` — conversion between SmartHopper interactions and custom `input[].parts[]` objects.
- `CustomApiSampleProvider.Streaming.cs` — newline-delimited JSON streaming adapter.
- `CustomApiSampleProvider.Batch.cs` — `IAIBatchProvider` implementation with provider-specific batch status and result parsing.
- `CustomApiSampleProviderModels.cs` — static model capability catalogue.
- `CustomApiSampleProviderSettings.cs` — settings descriptors and validation, including the secret `ApiKey` descriptor.
- `CustomApiSampleProviderFactory.cs` — factory discovered by SmartHopper.
- `AssemblyInfo.cs` — required SDK compatibility metadata.
- `provider.manifest.json` — optional host-facing provider metadata copied beside the DLL.

## Illustrative wire contract

Generation uses `POST /v1/generate` with `x-api-key` authentication:

```json
{
  "model": "custom-chat-small",
  "instructions": "system instructions",
  "input": [
    { "role": "user", "parts": [{ "type": "text", "text": "hello" }] }
  ],
  "generationConfig": { "temperature": 0.7, "maxOutputTokens": 1024 }
}
```

Responses use `candidates[0].output.parts[]` with `text`, `reasoning`, and `tool_call` part types. Streaming uses newline-delimited JSON at `/v1/generate:stream`; batch uses `/v1/batches` with inline `results`. These endpoints are illustrative: replace the constants and field mappings with the real provider contract, but preserve the SDK boundary (`PreCallCoreAsync`, `Encode`, `Decode`, `IStreamingAdapter`, `IAIBatchProvider`).

## Build

From the SDK repository root after building the SDK package:

```powershell
cd samples/SmartHopper.Providers.CustomApiSample
dotnet restore --configfile NuGet.config
dotnet build --configuration Release --no-restore
```

The output assembly is `SmartHopper.Providers.CustomApiSample.dll`, matching SmartHopper's provider discovery pattern.
