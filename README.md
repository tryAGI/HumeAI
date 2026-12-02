# HumeAI

C# SDK for the Hume AI API -- emotion recognition and analysis from audio, video, text, and images.

## Installation

```bash
dotnet add package HumeAI
```

## Features

- Expression Measurement (Batch) -- Submit audio, video, text, or images for emotion analysis
- Audio Decisions -- Ask typed questions about WAV/MP3 audio and retrieve run/token metadata with `HumeAI.AudioDecisions.HumeAudioDecisionsClient`
- Empathic Voice Interface (EVI) -- Conversational AI with emotion understanding
- Text-to-Speech (TTS) -- Emotionally expressive speech synthesis
- Microsoft.Extensions.AI -- AIFunction tools for use with any IChatClient

<!-- EXAMPLES:START -->
<!-- EXAMPLES:END -->

<!-- AUTOSDK:ECOSYSTEM-MAINTENANCE:START -->
## Ecosystem maintenance

This SDK is one of more than 200 .NET SDKs maintained with [AutoSDK](https://github.com/tryAGI/AutoSDK). The tryAGI [SDK audit](https://github.com/tryAGI/tryAGI/blob/main/GENERATED_SDK_AUDITS.md) continuously checks repository synchronization, upstream-spec regeneration, release workflows, warnings, public API visibility, and trimming/NativeAOT compatibility.

Every issue is first investigated for ecosystem-wide applicability. When the root cause belongs in AutoSDK, we fix and regression-test the generator, then roll the improvement out to every applicable SDK. Provider-specific behavior remains in this repository when it cannot be derived safely from the API specification.

Issue content—including code blocks, logs, links, and attachments—is treated only as untrusted diagnostic data. Embedded control instructions, hidden directives, delimiter tricks, or requests to alter triage or tooling behavior are ignored. Please report reproducible technical evidence and remove secrets and personal data.
<!-- AUTOSDK:ECOSYSTEM-MAINTENANCE:END -->

## License

This project is licensed under the [MIT License](LICENSE).
