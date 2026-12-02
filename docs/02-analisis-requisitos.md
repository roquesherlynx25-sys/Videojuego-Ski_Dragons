# 2. Análisis de requisitos

## 2.1 Requisitos funcionales (RF)
Prioridad: MVP = indispensable · Deseable · Extra.

| ID | Requisito | Prioridad | Clases principales | Pruebas |
|---|---|---|---|---|
| RF-01 | Solicitar usuario `jinete` y clave `dragon2026` (iguales para todos) antes de entrar | MVP | Autenticador, SesionUsuario, SessionManager, LoginUI | P-01, P-02 |
| RF-02 | Registrar hora de entrada, hora de salida y permanencia | MVP | SesionUsuario, SessionManager, Bitacora | P-03 |
| RF-03 | Menú inicial: inicio, modo, objetos equipables, tienda y personaje | MVP | MenuUI, TiendaPanelUI, EquipablesPanelUI, BiomasPanelUI | P-04 |
| RF-04 | Jugabilidad tipo Flappy Bird: aleteo, gravedad, avance automático, obstáculos y Game Over | MVP | Personaje, DragonController, GameManager, ObstacleSpawner | P-05 |
| RF-05 | Modo Infinito: puntos por torres, monedas y récord; dificultad por escalones | MVP | ModoInfinito, ModoJuego, HUD | P-06 |
| RF-06 | Modo Niveles: Tierra, Troposfera y Estratosfera con el % de la etapa y el nombre | MVP | ModoNiveles, Nivel, Tierra, Troposfera, Estratosfera | P-07 |
| RF-07 | Niveles restantes: Mesosfera, Termosfera, Exosfera y Galaxia (victoria) | Deseable | Nivel y clases hijas | P-07 |
| RF-08 | Modo Biomas: elegir un bioma desbloqueado, enemigos y dificultad según el bioma | MVP | ModoBiomas, Bioma, Sabana, Montanas, Grutas | P-15, P-16 |
| RF-09 | Biomas adicionales: Volcanes (hereda de Montañas), Selva, Desierto, Tundra, Taiga y Marino | Extra | Volcanes, Selva, Desierto, Tundra, Taiga, Marino | P-16 |
| RF-10 | Personajes: Jinete, Dragón Andary [Tiempo] y Dragón Gorgón [Dureza] | MVP | Personaje, Jinete, Dragon, DragonAndary, DragonGorgon | P-04, P-10 |
| RF-11 | Habilidad Tiempo (Andary): el tiempo corre a ×0.5 | MVP | HabilidadTiempo, DragonAndary | P-08 |
| RF-12 | Habilidad Dureza (Gorgón): escudo temporal; la duración depende del nivel | MVP | HabilidadDureza, DragonGorgon | P-09 |
| RF-13 | Toda habilidad tiene recarga, que varía según el nivel y el bioma | MVP | Habilidad, TablaHabilidades, Bioma | P-08, P-09 |
| RF-14 | Monedas, tienda y progreso: comprar, desbloquear biomas y guardar el avance | MVP | EstadoJugador, Inventario, Tienda, Articulo*, Persistencia | P-15, P-19, P-20 |
| RF-15 | Ángel: 3 fragmentos = tótem que revive; con 2, pregunta simple de POO | MVP | Angel, PreguntaPOO, BancoPreguntas, PreguntaUI | P-11, P-12 |
| RF-16 | Oveja: con dragón se quema y explota como palomita dando monedas; con Jinete es bomba de monedas | MVP | Oveja, OvejaEnJuego, PalomitasEfecto | P-13, P-14 |
| RF-17 | Runas: Escudo, Imán/Codicia y x2 (duplicar monedas) | Deseable | Runa, RunaEscudo, RunaImanCodicia, RunaDuplicarMonedas | P-18 |
| RF-18 | Enemigos según el bioma: Grifo Kivalair (roba monedas) y Goblin | MVP | Enemigo, Grifo, Goblin, EnemigoEnJuego | P-16, P-17 |
| RF-19 | Equipar objetos (Ángel y runas) desde el menú | MVP | IEquipable, EstadoJugador, EquipablesPanelUI | P-04, P-19 |

## 2.2 Requisitos no funcionales (RNF)
| ID | Requisito | Prioridad | Prueba |
|---|---|---|---|
| RNF-01 | Ambientación medieval y estilo gráfico coherente | Deseable | revisión visual |
| RNF-02 | El ejecutable corre en Windows sin Unity instalado | MVP | P-21 |
| RNF-03 | Lógica de juego en clases C# puras (sin `MonoBehaviour`), comentadas con `///` | MVP | revisión de código |
| RNF-04 | Los valores de balance viven en un solo lugar (tablas y propiedades de cada bioma) | Deseable | revisión de código |

## 2.3 Decisiones de diseño registradas
| Tema | Decisión final |
|---|---|
| Nombre | Sky Dragons |
| Acceso | Usuario `jinete`, clave `dragon2026` |
| Habilidades | 5 niveles; recarga, duración y precio de cada nivel en `TablaHabilidades` (ver `13-diseno-de-juego.md`) |
| Recarga por bioma | Cada bioma multiplica la recarga (×1.0 en Sabana a ×1.5 en Marino) |
| Enemigos por bioma | Grifo Kivalair y Goblin; la proporción depende del bioma |
| Dificultad en Biomas | La fija cada bioma (velocidad, separación de columnas, frecuencia y velocidad de enemigos); crece de un bioma al siguiente |
| Dificultad en Infinito | Sube cada 50 puntos (más velocidad, columnas más juntas, más enemigos), con topes |
| Precios | Crecientes con la dificultad; Sabana viene incluida (ver tabla en `13-diseno-de-juego.md`) |
| Ángel | Se gasta al revivir (3 fragmentos); reaparece al centro con 2 s de protección; se puede equipar uno de reserva que da 1 fragmento al empezar |
| Oveja | Aparece sola en Infinito y Biomas; no se equipa. Dragón: la quema; Jinete: bomba de monedas (mitad) |
| Runas | Escudo (tecla Q), Imán/Codicia (atrae monedas y reduce el robo del Grifo) y x2 (duplica monedas) |
| Guardado | `PlayerPrefs`: monedas, inventario (como texto) y récord de Infinito |
| Bitácora | `persistentDataPath/bitacora.txt` |
| Misiones | Fuera de alcance |

## 2.4 Matriz de trazabilidad
La relación requisito → clases → escena → pruebas está en las tablas anteriores. Escenas: `Login`, `MenuPrincipal` y `Juego`.
