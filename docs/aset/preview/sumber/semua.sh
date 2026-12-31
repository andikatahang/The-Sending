#!/usr/bin/env bash
# Gambar semua lembar (atau hanya yang disebut, mis. bash semua.sh A1 B2), empat sekaligus.
cd "$(dirname "$0")"
L="A1|A. Rumah keluarga (1): rancangan|A3,A4,A5,A6,A7,A8,A9,A10,A11
A2|A. Rumah keluarga (2): rancangan|A12,A13,A14,A15,A16,A17,A18,A20,A21
B1|B. Ritual dan media santet (1): rancangan|B1,B2,B3,B4,B5,B6,B7,B8,B9
B2|B. Ritual dan media santet (2): rancangan|B10,B11,B12,B13,B14,B15,B16,B17
C1|C. Tangan Raka dan alat: rancangan|C1,C2,C3,C4,C5,C6,C7,C8,C9
D1|D. Desa, makam, rumah Bu Sumi (1): rancangan|D1,D2,D3,D4,D5,D6,D7,D8,D9
D2|D. Desa, makam, rumah Bu Sumi (2): rancangan|D10,D11,D12,D13,D14,D15
E1|E. Rumah Pakde dan Watuireng (1): rancangan|E1,E2,E3,E4,E5,E6,E7,E8
E2|E. Rumah Pakde dan Watuireng (2): rancangan|E9,E10,E11,E12,E13,E14,E15,E16"
export -f 2>/dev/null; while IFS='|' read -r n j i; do [ $# -gt 0 ] && [[ " $* " != *" $n "* ]] && continue; printf '%s\0%s\0%s\0' "rancangan-$n" "$j" "$i"; done <<<"$L" | xargs -0 -n3 -P4 bash gambar.sh | grep -oE "GALAT.*|written.*" | sed 's/", source.*//' | cut -c1-400
