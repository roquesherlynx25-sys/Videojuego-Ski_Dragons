# 8. Codificación y conceptos de POO

## 8.1 Lenguaje, herramientas y convenciones
| Elemento | Detalle |
|---|---|
| Lenguaje | C# (Unity 6.3 LTS) |
| Motor | Unity 6.3 LTS, plantilla 2D con URP |
| Paquetes | TextMeshPro y uGUI (interfaz), Input System instalado (el juego usa la entrada clásica) |
| Control de versiones | Git y GitHub, ramas `main`, `develop`, `feature/*` y `docs/*` |
| Tamaño | 86 archivos `.cs`, unas 4 900 líneas |
| Estilo | Clases y métodos en PascalCase, campos privados en camelCase, comentarios `/// <summary>` en cada tipo y miembro público |
| Regla de diseño | El Dominio es C# puro: no hereda de `MonoBehaviour` ni usa `UnityEngine` (salvo `ColorRgb`, que existe justo para evitarlo) |

## 8.2 Carpetas de código
`Dominio/` (Personajes, Habilidades, Objetos, Enemigos, Biomas, Niveles, Modos, Tienda), `Control/`, `UI/` y `Datos/`. Detalle en `04-arquitectura.md` y en `CATALOGO_CLASES.md`.

## 8.3 Conceptos y mecanismos de POO aplicados
| Concepto | Dónde se aplica en el juego | Clase / archivo de evidencia |
|---|---|---|
| Clase y objeto | Todas las entidades: personajes, objetos, enemigos, biomas, niveles | `Personaje`, `Moneda`, `Grifo`, `Sabana`… |
| Atributos y métodos | Todas las clases | cualquiera de `Dominio/` |
| Encapsulamiento | Campos `private`/`protected` con propiedades de solo lectura; los cambios pasan por métodos que validan | `EstadoJugador.cs` (Monedas), `Personaje.cs` (Vidas), `Habilidad.cs` (Nivel, Recarga) |
| Abstracción | Clases base que solo definen lo común | `Personaje`, `Habilidad`, `ObjetoJuego`, `Enemigo`, `Bioma`, `Nivel`, `ModoJuego`, `ArticuloTienda`, `Runa` |
| Constructores y sobrecarga | `Personaje(nombre)` y `Personaje(nombre, vidas)`; `Habilidad(nombre)` y `Habilidad(nombre, nivel)`; `Oveja()` y `Oveja(recompensa)`; `Autenticador()` y `Autenticador(usuario, clave)` | `Personaje.cs`, `Habilidad.cs`, `Oveja.cs`, `Autenticador.cs` |
| Sobrecarga de métodos | `RecibirGolpe()` y `RecibirGolpe(dano)`; `RegistrarSalida()` y `RegistrarSalida(hora)` | `Personaje.cs`, `SesionUsuario.cs` |
| Herencia | `Personaje → Dragon → DragonAndary/DragonGorgon`; `Habilidad → HabilidadTiempo/HabilidadDureza`; `ObjetoJuego → Moneda/Angel/Oveja/Runa → RunaEscudo/…`; `Bioma → Sabana/…`, `Montanas → Volcanes`; `Nivel →` siete niveles; `ModoJuego →` tres modos; `Enemigo → Grifo/Goblin`; `ArticuloTienda →` cinco artículos | todas las carpetas de `Dominio/` |
| Polimorfismo (virtual/override) | `UsarHabilidad()`, `AlRecoger()`, `AlTocar()`, `Aplicar()`, `TextoProgreso()`, `MultiplicadorVelocidad`, `PrecioDesbloqueo` se comportan distinto según la clase | `Personaje`, `ObjetoJuego`, `Enemigo`, `ArticuloTienda`, `ModoJuego`, `Bioma` |
| Clases abstractas | Las nueve bases de arriba no se pueden instanciar | ver 8.4 |
| Interfaces | `IHabilidad` (la implementa `Habilidad`) e `IEquipable` (la implementan `Angel` y las runas) | `IHabilidad.cs`, `IEquipable.cs` |
| Composición / agregación | `Dragon` tiene una `Habilidad`; `RunaEscudo` tiene una `HabilidadDureza`; `EstadoJugador` tiene un `Inventario` y objetos equipados; `GameManager` tiene un `ModoJuego`; `Tienda` tiene artículos; `SessionManager` tiene una `SesionUsuario` | `Dragon.cs`, `RunaEscudo.cs`, `EstadoJugador.cs`, `GameManager.cs`, `Tienda.cs` |
| Enumeraciones | `EstadoPartida`, `OrigenObjeto` (Flags), `TipoModo`, `TipoBioma`, `EfectoContacto`, `ResultadoCompra`, `ResultadoLogin` | `Enums.cs`, `Autenticador.cs` |
| Propiedades (get/set) | `Nombre`, `Vidas`, `Nivel`, `Monedas`, `Puntos`, `MultiplicadorMonedas` | `Personaje.cs`, `ModoJuego.cs`, `EstadoJugador.cs` |
| Miembros estáticos / Singleton | `GameManager.Instancia`, `SessionManager.Instancia`, `Tienda.Instancia`; clases estáticas `SesionJuego`, `Persistencia`, `TablaHabilidades`, `CatalogoBiomas` | `GameManager.cs`, `SessionManager.cs`, `Tienda.cs`… |
| Manejo de excepciones | Validación en constructores (`ArgumentException`, `ArgumentNullException`) y `try/catch` al escribir la bitácora | `Personaje.cs`, `ObjetoJuego.cs`, `Bitacora.cs`, `PreguntaPOO.cs` |
| Colecciones y genéricos | `List<PreguntaPOO>`, `List<IEquipable>`, `HashSet<string>` en el inventario y el método genérico `ObtenerEquipado<T>()` | `BancoPreguntas.cs`, `EstadoJugador.cs`, `Inventario.cs` |
| Delegados y eventos | `OnMuerte`, `OnActivada`, `OnLista`, `OnMonedasCambiadas`, `OnProgresoCambiado`, `OnGameOver`, `OnVictoria`, `OnPreguntaRevivir`, `OnRevivir`, `OnMensaje` | `GameManager.cs`, `Habilidad.cs`, `EstadoJugador.cs`, `Personaje.cs` |
| Sobrescritura de `ToString()` | Texto de personajes, sesión, objetos, biomas y estado del jugador | `Personaje.cs`, `SesionUsuario.cs`, `Bioma.cs`, `EstadoJugador.cs` |
| Struct | `readonly struct ColorRgb` (color de fondo de cada nivel, sin depender de Unity) | `ColorRgb.cs` |
| Patrón método plantilla | `ArticuloTienda.Comprar()` valida y cobra; cada artículo define `Aplicar()` | `ArticuloTienda.cs` |
| Clases parciales | No se usaron (no son necesarias) | — |

## 8.4 Clases abstractas del proyecto
`Personaje`, `Dragon`, `Habilidad`, `ObjetoJuego`, `Runa`, `Enemigo`, `Bioma`, `Nivel`, `ModoJuego`, `ArticuloTienda`.

## 8.5 Interfaces
| Interfaz | Miembros | La implementan |
|---|---|---|
| `IHabilidad` | Nombre, Nivel, Duracion, RecargaTotal, RecargaRestante, EstaActiva, EstaLista, Activar(), Actualizar(dt) | `Habilidad` |
| `IEquipable` | Nombre, AlEquipar(jugador), AlDesequipar(jugador) | `Angel`, `Runa` (y sus hijas) |

## 8.6 Diseño para evitar errores
- Los valores de balance están en `TablaHabilidades`, en las propiedades de cada `Bioma` y en constantes con nombre (`Grifo.RoboBase`, `ArticuloAngel.PrecioAngel`, `Tienda.PrecioAndary`).
- La interfaz (HUD y paneles) solo escucha eventos: no cambia el estado del juego por su cuenta.
- La tienda devuelve un `ResultadoCompra` en lugar de lanzar excepciones para casos normales (sin monedas, ya adquirido).
