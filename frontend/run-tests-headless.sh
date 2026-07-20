#!/usr/bin/env bash
# Workaround para correr `ng test` en este entorno WSL sin Chrome/librerías del
# sistema instaladas y sin acceso a sudo interactivo. Descarga Chrome for Testing
# vía @puppeteer/browsers y extrae las .so faltantes (libnspr4, libnss3, etc.) de
# paquetes .deb con dpkg-deb, sin tocar el sistema. Ver tarea T021/T020a.
set -euo pipefail

CACHE_DIR="/tmp/claude-1000/browsers"
LIBS_DIR="/tmp/claude-1000/chrome-libs"
CHROME_BIN="$CACHE_DIR/chrome/linux-151.0.7922.34/chrome-linux64/chrome"

if [ ! -x "$CHROME_BIN" ]; then
  echo "Chrome no encontrado en $CHROME_BIN — correr la instalación manual una vez (ver historial de T021)." >&2
  exit 1
fi

LIBDIR=$(find "$LIBS_DIR/extracted" -name "libnspr4.so" -exec dirname {} \;)
export LD_LIBRARY_PATH="$LIBDIR:${LD_LIBRARY_PATH:-}"
export CHROME_BIN

npx ng test --watch=false --browsers=ChromeHeadless "$@"
