# Hardware compatibility report

Collected on 28 December 2026 from local Windows registry, Windows APIs and installed runtimes.

| Item | Detected |
|---|---|
| OS product string | Windows 10 Home Single Language |
| OS build | 26300.10251 (the product string and build do not agree clearly enough to label the release here) |
| Architecture | 64-bit |
| CPU | 11th Gen Intel Core i5-1135G7 @ 2.40 GHz |
| Memory | 7.7 GB reported by Windows |
| Display adapter | Intel Iris Xe Graphics |
| C: free space | 266.4 GB |
| .NET SDK | None installed |
| .NET runtimes | Microsoft.NETCore.App 6.0.33, 8.0.12, 9.0.7, 10.0.11; WindowsDesktop.App 6.0.33, 8.0.12, 9.0.7, 10.0.11 |
| NVIDIA tooling | `nvidia-smi` not installed; no longer used by the application or setup |

WMI inventory calls are denied in this environment. CPU, adapter, memory and disk were read from other local Windows interfaces. The system memory and CPU indicate that the small optional CPU model is the only sensible local starting point. CPU inference and speech will use more time than cloud services. Cloud AI remains the recommended path for responsive conversation. Intel acceleration is not enabled; the local inference build is CPU-only.

## Verification limits

The source targets .NET 10, and the .NET 10 runtime is present. The .NET 10 SDK is absent, so builds, C# tests, app startup, local-model inference, voice tests and Windows automation tests could not run here. Installing the SDK is required before those checks can be completed.
