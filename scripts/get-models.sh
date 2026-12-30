#!/usr/bin/env bash
# Downloads ITACHI's CPU local runtimes and models from their official publishers. Safe to re-run: finished files are skipped,
# partial files resume, and nothing is written outside this project folder.
# Usage: get-models.sh [small|core|reason|voice|all]
set -u
cd "$(dirname "$0")/.." || exit 1
M=models; mkdir -p $M/{llm,asr,audio,bin,tmp}
WHAT=${1:-all}
get() { # url file [sha256]
  if [ -s "$2" ]; then
    if [ -n "${3:-}" ]; then echo "$3  $2" | sha256sum -c --status || { echo "bad   $2 (remove it and retry)"; return 1; }; fi
    echo "have  $2"; return 0
  fi
  echo "get   $2"
  curl -fL --retry 5 --retry-delay 5 -C - -sS -o "$2.part" "$1" || { echo "FAIL  $2"; return 1; }
  if [ -n "${3:-}" ] && ! echo "$3  $2.part" | sha256sum -c --status; then rm -f "$2.part"; echo "FAIL  checksum for $2"; return 1; fi
  mv "$2.part" "$2"
}
HF=https://huggingface.co; GH=https://github.com
LLAMA=b13435

if [[ $WHAT == small || $WHAT == core || $WHAT == all ]]; then
  S=$GH/k2-fsa/sherpa-onnx/releases/download
  get $S/asr-models/silero_vad.onnx $M/audio/silero_vad.onnx
  get $S/speech-enhancement-models/gtcrn_simple.onnx $M/audio/gtcrn_simple.onnx
  get $S/kws-models/sherpa-onnx-kws-zipformer-gigaspeech-3.3M-2024-01-01.tar.bz2 $M/tmp/kws.tar.bz2 && tar -xjf $M/tmp/kws.tar.bz2 -C $M/audio
fi
if [[ $WHAT == core || $WHAT == all ]]; then
  S=$GH/k2-fsa/sherpa-onnx/releases/download
  get $S/tts-models/kokoro-multi-lang-v1_0.tar.bz2 $M/tmp/kokoro.tar.bz2 && tar -xjf $M/tmp/kokoro.tar.bz2 -C $M/audio
fi
if [[ $WHAT == reason || $WHAT == all ]]; then
  get $GH/ggml-org/llama.cpp/releases/download/$LLAMA/llama-$LLAMA-bin-win-cpu-x64.zip $M/tmp/llama.zip 370cb8d2d0c1735a5fb83eec6d4a6916f39566b9fbb864baee9f0d409b47189c
  [ -f $M/bin/llama/llama-server.exe ] || { mkdir -p $M/bin/llama; unzip -oq $M/tmp/llama.zip -d $M/bin/llama; }
  get $HF/google/gemma-4-E2B-it-qat-q4_0-gguf/resolve/main/gemma-4-E2B_q4_0-it.gguf $M/llm/gemma-4-E2B_q4_0-it.gguf fa401b55b07ee70a54c6dae3903c783a6e65064312529ea57175cb5f8dec6634
fi
if [[ $WHAT == voice || $WHAT == all ]]; then
  get $HF/ggerganov/whisper.cpp/resolve/main/ggml-large-v3-turbo-q5_0.bin $M/asr/ggml-large-v3-turbo-q5_0.bin 394221709cd5ad1f40c46e6031ca61bce88931e6e088c188294c6d5a55ffa7e2
  get $GH/ggml-org/whisper.cpp/releases/download/b5907/whisper-bin-x64.zip $M/tmp/whisper.zip ecca07b277d943e9b9f4712856a144b857271a6b333104e511e1988e80db582b
  [ -d $M/bin/whisper ] || { mkdir -p $M/bin/whisper; unzip -oq $M/tmp/whisper.zip -d $M/bin/whisper; }
fi
echo "done  $(du -sh $M | cut -f1) in $M"; df -h . | tail -1
