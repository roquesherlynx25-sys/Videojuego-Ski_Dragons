# Sky Dragons 🐉

Videojuego 2D tipo *Flappy Bird* con dragones en un ambiente medieval, hecho en **Unity 6.3 LTS** y **C#** como proyecto final de **Programación Orientada a Objetos** (3.er semestre, Licenciatura en Matemáticas Aplicadas y Computación).

> **Acceso al juego:** usuario `jinete` · clave `dragon2026`

## Qué incluye
- **Tres modos:** Infinito (con récord), Niveles (siete capas de la atmósfera, de la Tierra a la Galaxia) y Biomas (nueve escenarios).
- **Tres personajes:** Jinete, Dragón Andary (habilidad *Tiempo*) y Dragón Gorgón (habilidad *Dureza*), con habilidades de cinco niveles y tiempo de recarga.
- **Tienda y progreso guardado:** personajes, mejoras, runas, Ángeles y biomas se compran con las monedas recogidas.
- **Objetos:** Ángel (tótem que revive, con pregunta de POO), Oveja (explota como palomita o es bomba de monedas) y tres runas (Escudo, Imán/Codicia y x2).
- **Enemigos:** Grifo Kivalair (roba monedas) y Goblin.
- **Sesión:** login, y bitácora con hora de entrada, hora de salida y permanencia.

## Controles
| Acción | Tecla |
|---|---|
| Aletear | Espacio o clic |
| Habilidad del dragón | E |
| Escudo de la Runa de Escudo | Q |
| Reiniciar / volver al menú (al terminar la partida) | R / M |

## Cómo jugar
La guía paso a paso está en [`docs/14-guia-de-usuario.md`](docs/14-guia-de-usuario.md) (también en PDF: `docs/Guia_de_usuario.pdf`).

## Cómo ejecutarlo
- **Solo jugar:** descarga el `.zip` de *Releases*, descomprime **toda** la carpeta y abre `SkyDragons.exe` (Windows). Detalles en [`docs/10-instalacion-y-ejecucion.md`](docs/10-instalacion-y-ejecucion.md).
- **Abrir el proyecto:** instala Unity 6.3 LTS (ver `ProjectSettings/ProjectVersion.txt`), clona el repositorio, ábrelo desde Unity Hub y carga la escena `Assets/Scenes/Login.unity`.

## Estructura
```text
Assets/Scenes/    Login · MenuPrincipal · Juego
Assets/Scripts/   Dominio (C# puro) · Control · UI · Datos
Assets/Resources/Sprites/   arte opcional (si falta, el juego dibuja figuras de color)
docs/             documentación 00–14, catálogo de clases, diagramas, bocetos y evidencias
```

## Documentación
| Doc | Contenido |
|---|---|
| [00](docs/00-portada.md) | Portada e índice |
| [01](docs/01-definicion-problema.md) | Definición del problema |
| [02](docs/02-analisis-requisitos.md) · [03](docs/03-casos-de-uso.md) | Requisitos y casos de uso |
| [04](docs/04-arquitectura.md) · [05](docs/05-diagrama-clases.md) · [06](docs/06-secuencia-estados-escenas.md) | Arquitectura, diagramas de clases, estados y secuencias |
| [07](docs/07-algoritmos.md) | Algoritmos |
| [08](docs/08-codificacion-poo.md) · [CATALOGO_CLASES](docs/CATALOGO_CLASES.md) | Codificación y conceptos de POO |
| [09](docs/09-pruebas.md) | Pruebas y resultados |
| [10](docs/10-instalacion-y-ejecucion.md) | Instalación y ejecución |
| [11](docs/11-trabajo-futuro.md) | Trabajo futuro |
| [12](docs/12-anexos-creditos.md) | Anexos, créditos y evidencias |
| [13](docs/13-diseno-de-juego.md) | Reglas, tablas de balance y precios |
| [14](docs/14-guia-de-usuario.md) | **Guía de usuario: cómo jugar** |

## Equipo
| Rol | Integrante |
|---|---|
| Líder técnico | Sherlyn Ximena Roque De La O |
| Lógica POO | Pérez Ramírez Eduardo Julián |
| Unity / UI | Barragán Pinacho Ariadna |
| Docs / QA | Montaño Pérez Juan Antonio |

Facultad de Estudios Superiores Acatlán, UNAM · Grupo 1301 · Profesora: Dra. Georgina Eslava García.

## Créditos del arte
Solo se acredita lo que se use en la versión final (ver [`docs/12-anexos-creditos.md`](docs/12-anexos-creditos.md) para los pendientes de licencia).

**CC BY (crédito obligatorio)**
- *Whispers of Avalon – Dragon NPC*, de Leonard Pabin, CC BY 3.0. <https://opengameart.org/content/whispers-of-avalon-dragon-npc>
- *Flying Dragon (rework)*, de AntumDeluge, CC BY 3.0. <https://opengameart.org/content/flying-dragon-rework>
- *LPC Goblin Full Sheet*, de William.Thompsonj, CC BY 4.0. <https://opengameart.org/content/lpc-goblin-full-sheet>
- *God Angel NPC*, de Tracy, CC BY 3.0. <https://opengameart.org/content/god-angel-npc>
- *Lil Angel Guy*, de Lazer Carrot, CC BY 3.0. <https://opengameart.org/content/lil-angel-guy>
- *Livestock*, de brooss, CC BY 3.0. <https://opengameart.org/content/livestock-0>
- *Coins – Set 01*, de GameArtForge, CC BY 3.0. <https://opengameart.org/content/coins-set-01>

**CC0 (agradecimiento voluntario):** Kenney (Platformer Pack Medieval), XLIVE99 (Animated Pixel Torch), FabinhoSC (Background clouds and mountains parallax), Spring Spring (Pastel Caves), Emcee Flesher (Rocky Desert Landscape), Blackwolfdave (Forest Pass) y theidiotmachine (LPC Unfinished Bat Demon).

Licencias: [CC BY 3.0](https://creativecommons.org/licenses/by/3.0/) · [CC BY 4.0](https://creativecommons.org/licenses/by/4.0/) · [CC0 1.0](https://creativecommons.org/publicdomain/zero/1.0/)

## Estado
Versión 1.0 (entrega del 2 de diciembre de 2026). Cambios en [`CHANGELOG.md`](CHANGELOG.md); forma de trabajo en [`CONTRIBUTING.md`](CONTRIBUTING.md).
