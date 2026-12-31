#!/usr/bin/env bash
# Pakai: bash gambar.sh <nama-keluaran> "<judul>" A3,A4,...   -> ../<nama>.png
cd "$(dirname "$0")"; n=$(( ($(tr -cd , <<<"$3" | wc -c)+3)/3 )); D=$(cygpath -m "$PWD"); T=$(mktemp -d)
"/c/Program Files/Google/Chrome/Application/chrome.exe" --headless=new --disable-gpu-watchdog --enable-unsafe-swiftshader --use-angle=swiftshader --user-data-dir="$(cygpath -m $T)" --allow-file-access-from-files --hide-scrollbars --no-first-run --enable-logging=stderr --window-size=1800,$((100+n*520)) --screenshot="$D/../$1.png" "file:///${D// /%20}/lembar.html?id=$3&judul=${2// /%20}" 2>&1 | grep -E "GALAT|WAKTU|written|Uncaught"; rm -rf "$T"
