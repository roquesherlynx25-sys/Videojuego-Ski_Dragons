# Arma entrega\ProyectoFinal.zip a partir de la carpeta Build\ y el repositorio.
$ErrorActionPreference = "Stop"
$raiz = Split-Path -Parent $PSScriptRoot
$paq  = Join-Path $raiz "entrega\_paquete"
$dest = Join-Path $paq "ProyectoFinal"
if (Test-Path $paq) { Remove-Item $paq -Recurse -Force }
if (Test-Path (Join-Path $raiz "entrega\ProyectoFinal.zip")) { Remove-Item (Join-Path $raiz "entrega\ProyectoFinal.zip") }
if (-not (Test-Path (Join-Path $raiz "Build"))) { throw "Falta la carpeta Build\ (genera el ejecutable en Unity primero)" }
New-Item -ItemType Directory -Force -Path "$dest\Proyecto","$dest\Documentacion" | Out-Null
Copy-Item (Join-Path $raiz "Build") "$dest\Build" -Recurse
foreach ($d in "Assets","Packages","ProjectSettings") { Copy-Item (Join-Path $raiz $d) "$dest\Proyecto\$d" -Recurse }
Copy-Item (Join-Path $raiz "docs\*") "$dest\Documentacion" -Recurse
Copy-Item (Join-Path $raiz "docs\Etapas_de_elaboracion.pdf") $dest
Copy-Item (Join-Path $raiz "docs\Guia_de_usuario.pdf") $dest
Copy-Item (Join-Path $raiz "entrega\caratula.pdf") (Join-Path $dest "Caratula.pdf")
Copy-Item (Join-Path $raiz "README.md") $dest
Compress-Archive -Path $dest -DestinationPath (Join-Path $raiz "entrega\ProyectoFinal.zip")
Remove-Item $paq -Recurse -Force
Write-Host "Listo: entrega\ProyectoFinal.zip"
