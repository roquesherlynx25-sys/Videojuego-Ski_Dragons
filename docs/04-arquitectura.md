# 4. Arquitectura

## 4.1 Capas
El código se organiza en cuatro capas. La regla es que **las capas de abajo no conocen a las de arriba**: el Dominio no usa Unity.

| Capa | Carpeta | Contenido | Usa Unity |
|---|---|---|---|
| Presentación | `Assets/Scripts/UI/` | LoginUI, MenuUI, HUD, PreguntaUI, TiendaPanelUI, EquipablesPanelUI, BiomasPanelUI | Sí |
| Control | `Assets/Scripts/Control/` | GameManager, SessionManager, DragonController, ObstacleSpawner, ElementosJuego, EnemigoEnJuego, OvejaEnJuego, MonedaRecogible, ZonaPunto, FondoNivel, ArteJuego, UiRuntime | Sí |
| Dominio | `Assets/Scripts/Dominio/` | Personajes, Habilidades, Objetos, Enemigos, Biomas, Niveles, Modos, Tienda, EstadoJugador, Inventario | **No** (C# puro) |
| Datos | `Assets/Scripts/Datos/` | Persistencia, SesionJuego, SesionUsuario, Bitacora, BancoPreguntas, PreguntaPOO | Solo `PlayerPrefs` y archivos |

![Arquitectura por capas](assets/diagrama-15-arquitectura-capas.png)

## 4.2 Estructura de carpetas
```text
Assets/
├── Scenes/            Login · MenuPrincipal · Juego
├── Prefabs/           ParTorres (columnas con hueco, moneda y zona de punto)
├── Resources/Sprites/ arte opcional (se carga por nombre; ver 12-anexos-creditos.md)
└── Scripts/
    ├── Dominio/       Personajes · Habilidades · Objetos · Enemigos · Biomas · Niveles · Modos · Tienda
    ├── Control/       lógica ligada a Unity
    ├── UI/            pantallas y paneles
    └── Datos/         guardado, sesión, bitácora y preguntas
docs/                  documentación 00–13 y docs/assets/
ProjectSettings/, Packages/   configuración de Unity (versionada)
```

## 4.3 Comunicación entre capas
- **Eventos (delegados):** el Dominio y el GameManager avisan sin conocer a la interfaz (`OnMonedasCambiadas`, `OnProgresoCambiado`, `OnGameOver`, `OnVictoria`, `OnPreguntaRevivir`, `OnRevivir`, `OnMensaje`, `OnActivada`, `OnLista`, `OnMuerte`). El HUD se suscribe.
- **Singletons:** `GameManager.Instancia` (una por partida) y `SessionManager.Instancia` (vive entre escenas).
- **Clase estática `SesionJuego`:** lleva entre escenas el jugador, el modo, el bioma y el nombre de usuario.
- **Fábrica de elementos:** `ElementosJuego` crea desde código enemigos, ovejas y fragmentos, así el equipo no depende de prefabs que se rompan al combinar ramas.
- **Arte opcional:** `ArteJuego` busca `Resources/Sprites/NOMBRE.png`; si no existe, dibuja una figura de color. El juego funciona con o sin arte.

## 4.4 Tecnologías
Unity 6.3 LTS (2D, URP), C#, TextMeshPro, `PlayerPrefs`, Git y GitHub.
