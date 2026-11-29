# Guía de entrega (merge, build, zip y subida)

Esta guía cubre lo que solo se puede hacer con acceso a Unity y a GitHub. Todo lo demás (código, documentación, diagramas, PDFs) ya está en el repositorio.

## 1. Integrar y etiquetar (T42, T54)
```bash
git checkout develop && git pull
# (opcional) revisión cruzada: abrir un Pull Request por rama y que lo revise otra persona (T41)
git checkout main && git pull
git merge develop            # si hay conflictos de escenas, quedarse con la versión de develop
git push origin main
git tag -a v1.0 -m "Sky Dragons v1.0 – entrega final"
git push origin v1.0
```

## 2. Generar el ejecutable (T53)
1. Abre el proyecto en Unity 6.3 LTS (rama `main`). La Console debe quedar sin errores rojos.
2. *File → Build Profiles*: escenas en este orden: **Login (0)**, **MenuPrincipal (1)**, **Juego (2)**.
3. *Windows, Mac, Linux* → destino **Windows x86_64** → *Build* en la carpeta `Build/`.
4. Confirma que dentro de `Build/` están `SkyDragons.exe`, la carpeta `SkyDragons_Data` y los `.dll` de Unity.
5. Antes del build, borra del objeto `Atajos` de la escena `Juego` (y el script `AtajosPrueba`) si ya terminaron las pruebas.

## 3. Armar el .zip (T56)
Con la carpeta `Build/` generada, desde la raíz del repo:

**Linux / macOS / Git Bash**
```bash
bash entrega/crear-zip.sh
```
**Windows (PowerShell)**
```powershell
powershell -ExecutionPolicy Bypass -File entrega\crear-zip.ps1
```
El script crea `entrega/ProyectoFinal.zip` con:
```text
ProyectoFinal/
├── Build/                      ejecutable de Windows (copiado desde la carpeta Build/)
├── Proyecto/                   código fuente: Assets, Packages, ProjectSettings (sin Library, Temp, Logs, Obj, UserSettings)
├── Documentacion/              docs/ completa (00–14, catálogo, diagramas, evidencias)
├── Etapas_de_elaboracion.pdf   documento con todas las etapas
├── Guia_de_usuario.pdf
└── Caratula.pdf
```
El `.zip` **no se versiona** en Git: se adjunta como *Release* v1.0 en GitHub.

## 4. Revisión final contra la rúbrica (T57)
La hoja **Rubrica** del Excel ya trae la autoevaluación y la evidencia de cada criterio. Antes de subir, comprueba:
- [ ] El `.zip` abre y el `.exe` corre en otra computadora sin Unity (P-21).
- [ ] La carátula tiene el **grupo** (completar en `entrega/caratula.pdf`; el dato falta en el repo).
- [ ] El README muestra capturas y el usuario/clave de acceso.
- [ ] El documento de etapas y la bitácora de ejemplo (`docs/assets/sesion_ejemplo.txt`) están actualizados con el `bitacora.txt` real.

## 5. Subir (T58)
Un solo integrante sube `ProyectoFinal.zip` en *Actividades → Unidad 6* antes del **2 de diciembre de 2026**.
