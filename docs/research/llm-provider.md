# Research: LLM provider for mapping free text to Competências

Resolves [#3](https://github.com/Alyssonln/job-tracker/issues/3). Researched 2026-12-01 against vendor docs, pricing pages, SDK repos and NuGet. Prices are in USD per million tokens (MTok), standard tier, unless stated otherwise.

## Answer

- **Model:** Claude Haiku 5.5 (`claude-haiku-5-5`), called through the official `Anthropic` C# SDK.
- **Integration:** Use the SDK through the provider-agnostic `Microsoft.Extensions.AI` `IChatClient`, behind an app-owned port such as `ICompetenciaExtractor` in the Application layer. Get structured output from `GetResponseAsync<T>`.
- **Cost:** about **$0.001 per job description**, roughly **$1 per 1,000 extractions**.
- **Demo account:** it never calls the LLM. Its data is pre-computed and seeded. Any extraction from the demo goes to a deterministic fake extractor.
- **Real users:** results are cached by content hash, and a Console spend limit plus a per-user daily quota cap the cost.

OpenAI GPT-6 Luna is an equal alternative at the same price, and it has a free API tier. Because everything goes through `IChatClient`, switching providers means changing one DI registration.

## Comparison

| | Anthropic Claude Haiku 5.5 | OpenAI GPT-6 Luna / gpt-5-nano | Azure OpenAI (Foundry) | Google Gemini 3.1 Flash-Lite |
|---|---|---|---|---|
| Official .NET SDK | `Anthropic` 13.15.0 (official since v10), netstandard2.0 [1] | `OpenAI` 2.15.0, netstandard2.0 [5] | `Azure.AI.OpenAI` 2.9.0-beta.1, or `OpenAI` against the `/openai/v1/` endpoint [5] | `Google.GenAI` 2.2.0, net8.0/netstandard2.0, GA [8][9] |
| `IChatClient` built in | Yes, `client.AsIChatClient(model)` [1] | Through `Microsoft.Extensions.AI.OpenAI` 11.0.1 [11] | Through `Microsoft.Extensions.AI.OpenAI` [11] | Yes, `client.AsIChatClient(model)` [9] |
| Structured output | GA JSON-schema output with constrained decoding: "Always valid", "No retries needed for schema violations" [2]. The `IChatClient` adapter maps `ChatResponseFormat.ForJsonSchema` to native `output_config.format` [3] | Strict JSON schema (`CreateJsonSchemaFormat`) [5] | Same as OpenAI | `ResponseJsonSchema` [9] |
| Price in / out per MTok | $0.10 / $0.50 for prompts up to 100k tokens. Cache hit $0.01. Batch is half price [4] | Luna $0.10 / $0.50. nano $0.05 / $0.40. Batch is half price [6] | Not shown: the pricing page shows "$-" placeholders [12] | Flash-Lite 3.1: $0.25 / $1.50. Flash 3.6/3.8: $0.75 / $3.75 until 2026-12-31, then $1.50 / $7.50 [7] |
| Free tier | None. Minimum credit purchase is $5 [4] | Free tier in "allowed geographies", capped at $100/month. Build tier needs a $5 purchase [13] | $200 Azure free-account credit for 30 days. The page doesn't confirm it covers Foundry models [14] | Free tier exists, but free-tier content **is used to improve Google products** [7] |
| Rate limits (entry tier) | Start tier: 4,000 RPM, 2M ITPM, 400k OTPM. Monthly spend cap $500 [10] | Build tier: 5,000 RPM, 2M TPM (Luna) [13] | Per deployment quota | Shown only in AI Studio [15] |
| pt-BR quality | Haiku 5.5 scores 98.1% of its English score on Global-MMLU in Portuguese (Brazil) [16] | No first-party per-language figure found | Same models as OpenAI | No first-party per-language figure found |

## Reasoning

1. **Structured output reliability decides it, and Haiku 5.5 is the strongest documented option.** The mapping returns a fixed shape: a list of `{ competenciaId, level, evidence }`. Anthropic documents constrained decoding as GA for Haiku 5.5 [2]. Its C# `IChatClient` adapter passes the MEAI schema through to the native feature instead of relying on prompting [3]. One limit: numeric constraints (`minimum`/`maximum`) aren't supported [2]. Model the level as an `enum` (for example `Basico | Intermediario | Avancado`) rather than as a bounded integer.
2. **Cost is negligible with any of the small models.** See the estimate below. Price alone doesn't separate Haiku 5.5 from GPT-6 Luna: they cost the same.
3. **pt-BR has first-party evidence.** Anthropic publishes a Portuguese (Brazil) score for Haiku 5.5: 98.1% of English [16]. No other vendor publishes a comparable per-language figure. Still check it on a small pt-BR evaluation set; see the open questions.
4. **Gemini's free tier is disqualified for user data.** Real users paste job descriptions and describe their own knowledge, which is personal data under LGPD. Gemini's free tier uses that content to improve Google products [7], and its paid Flash-Lite costs 2.5x Haiku 5.5's input price and 3x its output price.
5. **Azure adds setup without a benefit here.** You need a resource, a deployment, quota and Entra ID setup. The prices weren't visible on the official page [12], and the free credit only lasts 30 days [14]. Choose Azure only if hosting ends up on Azure anyway; the same `IChatClient` code works with it.
6. **Microsoft.Extensions.AI is the integration layer whichever vendor you pick.** All three vendor SDKs provide an `IChatClient` [1][9][11]. MEAI adds:
   - typed `GetResponseAsync<T>` [17]
   - `UseDistributedCache()` response caching [11]
   - OpenTelemetry and logging middleware [11]
   - `DelegatingChatClient` for writing your own rate limiter [11]

## Cost estimate

Assumptions for a typical extraction request:

- **System prompt plus catalog:** about 3,000 tokens (around 150 Competências at roughly 20 tokens each, including their ids).
- **Job description:** about 2,000 tokens. That's the issue's 1–2k figure after Claude's newer tokenizer, which produces about 30% more tokens [4].
- **Output:** about 500 tokens of JSON.

| | Haiku 5.5 | GPT-6 Luna | Gemini 3.1 Flash-Lite (paid) |
|---|---|---|---|
| Input (5k tokens) | $0.0005 | $0.0005 | $0.00125 |
| Output (500 tokens) | $0.00025 | $0.00025 | $0.00075 |
| **Per request** | **≈ $0.00075** | **≈ $0.00075** | **≈ $0.002** |
| 1,000 requests | ≈ $0.75 | ≈ $0.75 | ≈ $2 |

Prompt caching on the static catalog prefix would cut the catalog part of the input to $0.01/MTok [4]. That's worth doing, but at this traffic it hardly matters. The $5 minimum Anthropic credit covers roughly 6,000 extractions.

## Keeping demo and AI cost at zero

1. **Demo account never calls the LLM.** Seed the demo account with Vagas whose Competências are already extracted and stored, the same rows a real extraction would write. A `DemoCompetenciaExtractor` or `FakeCompetenciaExtractor` handles any new paste in a demo session. It's a deterministic keyword and alias matcher over the catalog. The extractor is chosen per request from the user's demo flag, so the demo stays fully interactive at zero cost.
2. **Persist results, not just cache them.** Extraction output is domain data: the required Competências of a Vaga, or the self-assessed levels in a profile. Store it with the Vaga or profile and only re-extract when the text changes. Also keep a lookup table keyed by `SHA-256(normalized text + catalogVersion + promptVersion)`, so the same pasted job description (common across users) is never billed twice. MEAI's `UseDistributedCache()` [11] can serve as a second layer, but the explicit table is easier to reason about and survives restarts.
3. **Hard caps.**
   - Set a monthly spend limit in the Claude Console below the tier cap, for example $5. Requests over it fail with a 400 error rather than charging more [10].
   - Add a per-user daily extraction quota in the app, using a rate-limiting `DelegatingChatClient` or plain application logic [11].
   - Handle `enforced_spend_limit_reached` and 429 by degrading to the fake extractor with a "suggestions unavailable, pick manually" message [10].
4. **Manual fallback is the baseline.** The user can always choose Competências from the catalog by hand. The LLM only pre-fills suggestions, so its absence never blocks a flow.

## Testability and architecture

```text
Domain          GapCalculator (pure, deterministic): no AI, no DB
Application     ICompetenciaExtractor   ← port owned by the app
                  Task<IReadOnlyList<CompetenciaMatch>> ExtractAsync(string text, ExtractionKind kind, CatalogSnapshot catalog, CancellationToken ct)
Infrastructure  LlmCompetenciaExtractor(IChatClient) → GetResponseAsync<ExtractionResult>
                FakeCompetenciaExtractor (keyword/alias matcher): demo + tests
API / DI        AddChatClient(new AnthropicClient().AsIChatClient("claude-haiku-5-5"))
                  .UseLogging().UseOpenTelemetry()
```

- **Keep `IChatClient` out of the Application layer.** The port speaks domain types (`CompetenciaMatch`), so use-case tests just inject the fake.
- **Validate model output in the adapter.** Drop any `competenciaId` that isn't in the catalog snapshot, clamp levels to the enum, and de-duplicate. Constrained decoding guarantees the shape but not the meaning.
- **Adapter tests:** run `LlmCompetenciaExtractor` against a stub `IChatClient` that returns recorded JSON. That needs no network and no cost.
- **Optional live evaluation:** keep about 20 labelled job descriptions (pt-BR and English) behind an environment variable and run them manually or on a schedule, never in CI by default.

## Open questions (candidate tickets)

- **Catalog in the prompt or retrieval?** Sending the whole catalog is fine up to a few hundred entries. If the catalog grows large, pre-filter candidates with embeddings or keywords first.
- **Level scale:** what values the required and self levels take, and how the scale is worded for the LLM. This depends on how the gap engine compares levels.
- **Unknown skills:** what happens to skills in a job description that aren't in the catalog. Ignore them, or queue them as "suggested Competências" for curation?
- **LGPD and data processing:** whether sending user-described knowledge to a US model provider needs disclosure or consent text. See the Privacy / LGPD item on the map.
- **OpenAI free tier:** whether Brazil is an "allowed geography" for OpenAI's free API tier [13], and whether that tier's data terms are acceptable. If both hold, GPT-6 Luna could run at $0 for an MVP.
- **pt-BR evaluation:** a small labelled set to confirm extraction quality before committing to a model.

## Sources

1. Anthropic C# SDK docs: https://platform.claude.com/docs/en/api/sdks/csharp (redirects to `/cli-sdks-libraries/sdks/csharp`); NuGet `Anthropic` 13.15.0: https://www.nuget.org/packages/Anthropic
2. Anthropic structured outputs: https://platform.claude.com/docs/en/build-with-claude/structured-outputs
3. Anthropic SDK `IChatClient` adapter, `ResponseFormat` → `OutputConfig.Format`: https://github.com/anthropics/anthropic-sdk-csharp/blob/main/src/Anthropic/AnthropicClientExtensions.cs
4. Anthropic pricing: https://platform.claude.com/docs/en/about-claude/pricing
5. OpenAI .NET SDK: https://github.com/openai/openai-dotnet; NuGet `OpenAI` 2.15.0
6. OpenAI API pricing: https://developers.openai.com/api/docs/pricing
7. Gemini API pricing: https://aistudio.google.com/docs/pricing (formerly ai.google.dev/gemini-api/docs/pricing)
8. Gemini SDK libraries: https://aistudio.google.com/docs/libraries
9. Google GenAI .NET SDK: https://github.com/googleapis/dotnet-genai; NuGet `Google.GenAI` 2.2.0
10. Anthropic rate and spend limits: https://platform.claude.com/docs/en/api/rate-limits
11. Microsoft.Extensions.AI: https://learn.microsoft.com/en-us/dotnet/ai/microsoft-extensions-ai and https://learn.microsoft.com/en-us/dotnet/ai/ichatclient; NuGet `Microsoft.Extensions.AI` 11.0.1
12. Azure OpenAI pricing: https://azure.microsoft.com/en-us/pricing/details/cognitive-services/openai-service/
13. OpenAI rate limits and usage tiers: https://developers.openai.com/api/docs/guides/rate-limits
14. Azure free account: https://azure.microsoft.com/en-us/pricing/purchase-options/azure-account
15. Gemini rate limits: https://aistudio.google.com/docs/rate-limits
16. Anthropic multilingual support: https://platform.claude.com/docs/en/build-with-claude/multilingual-support
17. MEAI structured output quickstart: https://learn.microsoft.com/en-us/dotnet/ai/quickstarts/structured-output
