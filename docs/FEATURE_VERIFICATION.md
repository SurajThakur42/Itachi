# Feature verification report

Status reflects source inspection and checks performed on 28 December 2026. “Present, not runtime-tested” means code or UI exists, but this environment could not execute it.

| Feature | Implementation status | Check performed | Result / limitation |
|---|---|---|---|
| Windows glass cockpit, floating UI, settings and shortcuts | Present | Inspected existing C# desktop projects and assets; UI implementation retained | Not launched; .NET SDK missing |
| Character-specific eye artwork | Replaced by original gold lattice as the only shader eye design | Inspected the eye shader and default settings path | Shader artwork removed; UI was not launched |
| Original product name and all branded assets | Not completed | Read `NOTICE.md` and inspected project identity assets | Existing ITACHI product name and screenshots remain; a full product rebrand is still needed before public reuse |
| Gemini, OpenAI, Anthropic, OpenRouter, Groq and OpenAI-compatible providers | Present | Inspected provider registry and cloud client | Connections not tested; no configured credentials |
| CPU local AI | Changed to upstream llama.cpp Windows CPU package, zero GPU layers, bounded threads and smaller context | Inspected package URL, upstream SHA-256 attestation and process arguments | Build, download and inference not run |
| CPU speech recognition | Changed to upstream whisper.cpp Windows x64 package | Inspected package URL and pinned SHA-256 | Download and microphone/recognition tests not run |
| Local English/Hindi speech synthesis | Existing Kokoro CPU implementation | Inspected CPU provider setting | Not run |
| Windows voice fallback | Existing Windows speech synthesis implementation | Inspected implementation | Not run |
| Memory guidance and CPU model selection | Added RAM report, model sizing notes, small-model default and warning before undersized downloads | Inspected Settings and download catalog changes | UI not run on this machine |
| Persistent memory, planning, tasks and reminders | Existing service and database modules | Inspected source layout and architecture docs | Unit tests not run |
| Research, source citations and visual explanations | Existing research/knowledge modules | Inspected source layout and architecture docs | Network/API checks not run |
| Windows app and UI automation | Existing Hands and service modules | Inspected source layout | Automation tests not run |
| Safety permissions, action history and emergency stop | Existing Guardian and shortcut paths | Inspected source layout and security docs | Unit tests not run |
| Google, GitHub, phone and cloud integrations | Existing connectors and worker files | Inspected integration docs and source files | No credentials or live service tests |
| Setup script NVIDIA independence | Removed the `nvidia-smi` gate; added best-effort RAM reporting | PowerShell parser validation and source search | Syntax passed; script was not run end-to-end |
| Build and C# test suite | Project/test files exist | Attempted `dotnet build` | Blocked: .NET SDK is not installed; only runtimes are present |
| App startup and hardware voice tests | Not verified | Attempt not possible without a build | Requires SDK and successful build |

No AI provider connection, model download, microphone, application startup or Windows automation is claimed as working from this verification run.
