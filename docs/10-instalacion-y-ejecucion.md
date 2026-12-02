# 10. Instalación y ejecución

## 10.1 Ejecutar el juego (sin Unity)
1. Descarga `SkyDragons_v1.0.zip` desde **Releases** del repositorio (o usa la carpeta `Build` del paquete de entrega).
2. Descomprime **toda** la carpeta (el `.exe` necesita la carpeta `SkyDragons_Data` y sus DLL junto a él).
3. Abre `SkyDragons.exe` (Windows 10 u 11, 64 bits).
4. Inicia sesión con: **usuario `jinete`** · **clave `dragon2026`**.

Si Windows muestra «Smart App Control» o bloquea el programa: clic derecho en el `.zip` → Propiedades → *Desbloquear* antes de descomprimir. Si Unity avisa «Burst could not load», genera el build con Burst desactivado (Project Settings → Burst AOT Settings).

## 10.2 Controles
| Acción | Tecla |
|---|---|
| Aletear | Espacio o clic izquierdo |
| Habilidad del dragón (Tiempo o Dureza) | E |
| Escudo de la Runa de Escudo | Q |
| Reiniciar (Game Over o Victoria) | R |
| Volver al menú (Game Over o Victoria) | M |
| Iniciar sesión | Enter |

## 10.3 Abrir el código fuente en Unity
1. Instala **Unity Hub** y **Unity 6.3 LTS** (la misma versión exacta que indica `ProjectSettings/ProjectVersion.txt`).
2. Clona el repositorio: `git clone https://github.com/roquesherlynx25-sys/Videojuego-Ski_Dragons.git` y cambia a la rama `main` (versión estable) o `develop`.
3. En Unity Hub: *Add → Add project from disk* y elige la carpeta del repositorio. La primera apertura tarda porque regenera `Library/`.
4. Abre la escena `Assets/Scenes/Login.unity` y pulsa Play.

## 10.4 Generar el ejecutable
1. *File → Build Profiles*: confirma que las escenas están en este orden: `Login` (0), `MenuPrincipal` (1), `Juego` (2).
2. Plataforma *Windows, Mac, Linux* con destino **Windows x86_64**.
3. *Build* a la carpeta `Build/` y comprime toda la carpeta resultante.
4. Prueba el `.exe` en otra computadora sin Unity (caso P-21).

## 10.5 Archivos que escribe el juego
| Archivo | Dónde | Contenido |
|---|---|---|
| `bitacora.txt` | `Application.persistentDataPath` (en Windows, `%USERPROFILE%\AppData\LocalLow\<empresa>\<producto>\`) | Usuario, hora de entrada, hora de salida y permanencia de cada sesión |
| Progreso | Registro de Windows (`PlayerPrefs`) | Monedas, inventario y récord del modo Infinito |
