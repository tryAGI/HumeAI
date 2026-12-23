#!/usr/bin/env bash
set -euo pipefail

# Run from the HumeAI library directory, like generate.sh.
# The Audio Decisions service has its own official OpenAPI and production host.
spec="audio-decisions-openapi.json"
temporary="$(mktemp "${spec}.XXXXXX")"
trap 'rm -f "$temporary"' EXIT
curl --fail --silent --show-error --location --max-time 60 \
  https://dev.hume.ai/openapi/audio-decisions-api.json \
  --output "$temporary"
mv "$temporary" "$spec"

# Only this independently generated service is replaced.
rm -rf Generated/AudioDecisions
autosdk generate "$spec" \
  --namespace HumeAI.AudioDecisions \
  --clientClassName HumeAudioDecisionsClient \
  --json-serializer-context AudioDecisionsSourceGenerationContext \
  --targetFramework net10.0 \
  --security-scheme ApiKey:Header:X-Hume-Api-Key \
  --output Generated/AudioDecisions \
  --exclude-deprecated-operations
