# 12. Anexos, créditos y evidencias

## 12.1 Criterios para elegir licencia
Cuando un recurso ofrece varias licencias, el equipo elige una sola y la más permisiva: **CC0**, luego **CC BY**, luego OGA-BY. Se evitan CC BY-SA y GPL.

- **CC0:** no exige crédito; se lista por transparencia.
- **CC BY:** exige dar crédito con título, autor, enlace y licencia.
- Solo se acreditan los recursos que realmente están en el proyecto.
- Los créditos aparecen en este documento y en el README.

## 12.2 Recursos y licencias
| N.º | Recurso | Autor | Licencia | ¿Crédito? | Uso previsto | Nombre de archivo en `Resources/Sprites/` |
|---|---|---|---|---|---|---|
| 1 | Whispers of Avalon – Dragon NPC | Leonard Pabin | CC BY 3.0 | Sí | Dragón Andary | `dragon_andary` |
| 2 | Platformer Pack Medieval | Kenney (kenney.nl) | CC0 | No | Torres, castillo y obstáculos | (prefab `ParTorres`) |
| 3 | Animated Pixel Torch | XLIVE99 | CC0 | No | Decoración con antorchas | — |
| 4 | Flying Dragon (rework) | AntumDeluge | CC BY 3.0 | Sí | Dragón Gorgón | `dragon_gorgon` |
| 5 | Background clouds and mountains parallax | FabinhoSC | CC0 | No | Fondo del bioma Montañas | `fondo_bioma_montanas` |
| 6 | LPC Goblin Full Sheet | William.Thompsonj | CC BY 4.0 | Sí | Enemigo Goblin | `goblin` |
| 7 | Pastel Caves | Spring Spring | CC0 | No | Fondo del bioma Grutas | `fondo_bioma_grutas` |
| 8 | Rocky Desert Landscape (layered, looping) | Emcee Flesher | CC0 | No | Fondo del bioma Desierto | `fondo_bioma_desierto` |
| 9 | God Angel NPC | Tracy | CC BY 3.0 *(por confirmar)* | Sí | Fragmento / Ángel | `fragmento_angel` |
| 10 | Lil Angel Guy | Lazer Carrot | CC BY 3.0 *(por confirmar)* | Sí | Alternativa del Ángel | — |
| 11 | Livestock | brooss | CC BY 3.0 | Sí | Oveja | `oveja` |
| 12 | Coins – Set 01 | GameArtForge | CC BY 3.0 *(por confirmar)* | Sí | Moneda | — |
| 13 | Forest Pass | Blackwolfdave | CC0 | No | Fondo de bioma (Selva) | `fondo_bioma_selva` |
| 14 | Sabana (Freepik / Magnific) | brgfx | **Sin definir** | Por revisar | Fondo del bioma Sabana | `fondo_bioma_sabana` |
| 15 | LPC Unfinished Bat Demon | theidiotmachine | CC0 | No | Enemigo alternativo | — |

### Enlaces de origen
1. <https://opengameart.org/content/whispers-of-avalon-dragon-npc>
2. <https://kenney.nl/assets/platformer-pack-medieval>
3. <https://opengameart.org/content/animated-pixel-torch>
4. <https://opengameart.org/content/flying-dragon-rework>
5. <https://opengameart.org/content/background-clouds-and-mountains-parallax>
6. <https://opengameart.org/content/lpc-goblin-full-sheet>
7. <https://opengameart.org/content/pastel-caves>
8. <https://opengameart.org/content/rocky-desert-landscape-layered-looping>
9. <https://opengameart.org/content/god-angel-npc>
10. <https://opengameart.org/content/lil-angel-guy>
11. <https://opengameart.org/content/livestock-0>
12. <https://opengameart.org/content/coins-set-01>
13. <https://opengameart.org/content/forest-pass>
14. Página de Magnific (Freepik) indicada en la tabla de Ari
15. <https://opengameart.org/content/lpc-unfinished-bat-demon>

## 12.3 Texto de atribución
Este bloque se copia al README (y a una pantalla de créditos si se agrega). **Solo debe quedar lo que de verdad se use** en el build final.

### Recursos con licencia CC BY (crédito obligatorio)
- *Whispers of Avalon – Dragon NPC*, de Leonard Pabin. CC BY 3.0. <https://opengameart.org/content/whispers-of-avalon-dragon-npc>
- *Flying Dragon (rework)*, de AntumDeluge. CC BY 3.0. <https://opengameart.org/content/flying-dragon-rework>
- *LPC Goblin Full Sheet*, de William.Thompsonj. CC BY 4.0. <https://opengameart.org/content/lpc-goblin-full-sheet>
- *God Angel NPC*, de Tracy. CC BY 3.0. <https://opengameart.org/content/god-angel-npc>
- *Lil Angel Guy*, de Lazer Carrot. CC BY 3.0. <https://opengameart.org/content/lil-angel-guy>
- *Livestock*, de brooss. CC BY 3.0. <https://opengameart.org/content/livestock-0>
- *Coins – Set 01*, de GameArtForge. CC BY 3.0. <https://opengameart.org/content/coins-set-01>

### Recursos CC0 (agradecimiento voluntario)
Kenney (Platformer Pack Medieval), XLIVE99 (Animated Pixel Torch), FabinhoSC (Background clouds and mountains parallax), Spring Spring (Pastel Caves), Emcee Flesher (Rocky Desert Landscape), Blackwolfdave (Forest Pass) y theidiotmachine (LPC Unfinished Bat Demon).

### Licencias
- CC BY 3.0: <https://creativecommons.org/licenses/by/3.0/>
- CC BY 4.0: <https://creativecommons.org/licenses/by/4.0/>
- CC0 1.0: <https://creativecommons.org/publicdomain/zero/1.0/>

## 12.4 Cómo se integra el arte en Unity
El juego **funciona sin arte** (figuras de color). Para usar un dibujo basta soltar el PNG en `Assets/Resources/Sprites/` con estos nombres exactos (minúsculas, sin espacios ni acentos); en Unity, el PNG debe importarse como *Sprite (2D and UI)*:

| Archivo | Se usa para |
|---|---|
| `jinete`, `dragon_andary`, `dragon_gorgon` | El personaje en la partida |
| `grifo`, `goblin` | Los enemigos |
| `oveja`, `fragmento_angel` | La oveja y el fragmento de Ángel |
| `fondo_base` | Fondo del modo Infinito |
| `fondo_tierra`, `fondo_troposfera`, `fondo_estratosfera`, `fondo_mesosfera`, `fondo_termosfera`, `fondo_exosfera`, `fondo_galaxia` | Fondos del modo Niveles |
| `fondo_bioma_sabana`, `fondo_bioma_montanas`, `fondo_bioma_grutas`, `fondo_bioma_volcanes`, `fondo_bioma_selva`, `fondo_bioma_desierto`, `fondo_bioma_tundra`, `fondo_bioma_taiga`, `fondo_bioma_marino` | Fondos del modo Biomas |

## 12.5 Pendientes de arte y licencias
1. **Sabana (n.º 14):** la tabla decía «Anonymous user», que no es una licencia. Los archivos gratuitos de Magnific suelen exigir atribución y tienen condiciones propias: leer sus términos o sustituirlo por un fondo CC0 (OpenGameArt o Kenney).
2. **Licencias sin confirmar:** abrir la página de los Ángeles (9 y 10) y de las Monedas (12) y confirmar la licencia (OpenGameArt no permitió abrirlas durante la revisión).
3. **Dragón azul-verde (n.º 1):** el archivo anotado es un PDF; para Unity se necesita el PNG o *spritesheet*.
4. **Dos ángeles:** con uno basta; si solo se usa uno, quitar el otro de los créditos.
5. **Enemigo:** el recurso del demonio murciélago (n.º 15) no se usa porque el enemigo del juego es el Goblin; si no se integra, quitarlo de la tabla.
6. **Autor de Kenney:** la tabla decía S/N; el autor es Kenney.
7. **Faltan recursos:** botones e interfaz (Kenney tiene packs CC0), fondos de Tundra, Taiga, Marino y Volcanes, y todo el sonido y la música.

## 12.6 Evidencias de las pruebas
| Archivo en `docs/assets/` | Prueba | Qué muestra |
|---|---|---|
| `P-01-login.png` | P-01 | Pantalla de inicio de sesión |
| `P-04-menu-sesion.png` | P-04 | Menú con usuario, hora de entrada y permanencia |
| `P-05-game-over-infinito.png` | P-06 | Game Over del modo Infinito con el récord |
| `P-07-game-over-niveles.png` | P-07 | Game Over del modo Niveles con nivel y etapa |
| `P-07-victoria-niveles.png` | P-07 | Victoria al completar el último nivel |
| `P-12-pregunta-angel.png` | P-12 | Pregunta de POO al perder con 2 fragmentos del Ángel |
| `captura-bitacora.png` | P-03 | Archivo `bitacora.txt` abierto |
| `sesion_ejemplo.txt` | P-03 | Bitácora de ejemplo con cinco sesiones (mismo formato que el juego) |
| `pruebas-dominio/resultado.txt` | todas | Resultado de las pruebas automáticas del dominio (39 de 39) |

> **Nota:** `sesion_ejemplo.txt` es una bitácora **de ejemplo** con cinco sesiones; se generó con el mismo código del juego (`SesionUsuario.ResumenBitacora()`), así que tiene el formato exacto de cada línea: `Usuario: … | Entrada: dd/MM/yyyy HH:mm:ss | Salida: … | Permanencia: HH:mm:ss`. El archivo real que escribe el juego es `bitacora.txt` (ver `captura-bitacora.png`).

## 12.7 Diagramas y bocetos
Todos los PNG y los archivos `.dot` que los generan están en `docs/assets/` (`diagrama-1-…` a `diagrama-15-…`). Los bocetos de interfaz (login, menú, HUD, tienda y pregunta del Ángel) están en `docs/assets/bocetos/`. Ver `05-diagrama-clases.md` y `06-secuencia-estados-escenas.md`.
