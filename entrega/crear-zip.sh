#!/usr/bin/env bash
# Arma entrega/ProyectoFinal.zip a partir de la carpeta Build/ y el repositorio.
set -e
RAIZ="$(cd "$(dirname "$0")/.." && pwd)"
DEST="$RAIZ/entrega/_paquete/ProyectoFinal"
rm -rf "$RAIZ/entrega/_paquete" "$RAIZ/entrega/ProyectoFinal.zip"
mkdir -p "$DEST/Proyecto" "$DEST/Documentacion"

if [ ! -d "$RAIZ/Build" ]; then echo "ERROR: falta la carpeta Build/ (genera el ejecutable en Unity primero)"; exit 1; fi
cp -r "$RAIZ/Build" "$DEST/Build"
for d in Assets Packages ProjectSettings; do cp -r "$RAIZ/$d" "$DEST/Proyecto/$d"; done
cp -r "$RAIZ/docs/." "$DEST/Documentacion/"
cp "$RAIZ/docs/Etapas_de_elaboracion.pdf" "$DEST/"
cp "$RAIZ/docs/Guia_de_usuario.pdf" "$DEST/"
cp "$RAIZ/entrega/caratula.pdf" "$DEST/Caratula.pdf"
cp "$RAIZ/README.md" "$DEST/"
(cd "$RAIZ/entrega/_paquete" && zip -r -q "../ProyectoFinal.zip" ProyectoFinal)
rm -rf "$RAIZ/entrega/_paquete"
echo "Listo: entrega/ProyectoFinal.zip"
