# Catálogo de clases – Sky Dragons

Generado a partir del código de `Assets/Scripts/` (rama `develop`). Sirve de base al diagrama de clases (`05-diagrama-clases.md`).
Notación: *abstracta*, `interface`, `enum`, `struct`, `static`. Solo se listan los miembros públicos y protegidos; el texto sale de los comentarios `///` del código.

Total: **93 tipos** en 12 carpetas.

## Dominio

### EstadoPartida

*enum* · `Dominio/Enums.cs`

Estados posibles de una partida. El GameManager cambia entre ellos.

Valores: Jugando, Pregunta, GameOver, Victoria

### OrigenObjeto

*enum* · `Dominio/Enums.cs`

Valores: Ninguno, Tienda, Biomas, Ambos

### TipoModo

*enum* · `Dominio/Enums.cs`

Modos de juego disponibles.

Valores: Infinito, Niveles, Biomas

### TipoBioma

*enum* · `Dominio/Enums.cs`

Biomas del juego (sin acentos ni eñe para usarlos como clave).

Valores: Sabana, Montanas, Grutas, Volcanes, Selva, Desierto, Tundra, Taiga, Marino

### EfectoContacto

*enum* · `Dominio/Enums.cs`

Qué le pasa al jugador cuando un enemigo lo toca.

Valores: Ninguno, RoboMonedas, MataDragon

### ResultadoCompra

*enum* · `Dominio/Enums.cs`

Resultado de intentar comprar algo en la tienda.

Valores: Exito, MonedasInsuficientes, YaAdquirido, NivelMaximo, NoDisponible

### EstadoJugador

*class* · `Dominio/EstadoJugador.cs`

Guarda todo lo que tiene el jugador: monedas, fragmentos de Ángel de la partida, objetos equipados, el personaje elegido y su inventario (lo comprado en la tienda).

| Miembro | Descripción |
|---|---|
| `public int Monedas` | Monedas disponibles (solo se cambian con los métodos). |
| `public int FragmentosAngel` | Fragmentos de Ángel reunidos en la partida actual. |
| `public int MultiplicadorMonedas` | Multiplicador de monedas. |
| `public float FactorRobo` | Fracción de lo que roba el Grifo (1 = todo; la Runa de Codicia lo baja a 0.5). |
| `public Personaje PersonajeSeleccionado` | Personaje con el que se va a jugar. |
| `public Inventario Inventario` | Lo comprado en la tienda (personajes, biomas, niveles, runas, Ángeles). |
| `public IReadOnlyList&lt;IEquipable&gt; Equipados` | Objetos equipados en la partida, en solo lectura. |
| `public event Action&lt;int&gt; OnMonedasCambiadas` | Evento: cambió la cantidad de monedas. |
| `public event Action&lt;int&gt; OnFragmentosCambiados` | Evento: cambió la cantidad de fragmentos de Ángel. |
| `public void AgregarMonedas(int cantidad)` | Suma monedas aplicando el multiplicador activo. |
| `public bool GastarMonedas(int cantidad)` | Gasta monedas. Devuelve false si no alcanzan. |
| `public int PerderMonedas(int cantidad)` | Pierde monedas (por ejemplo, un robo). Devuelve cuántas perdió de verdad. |
| `public void AgregarFragmentoAngel()` | Suma un fragmento de Ángel. |
| `public bool GastarFragmentosAngel(int cantidad)` | Gasta fragmentos de Ángel. Devuelve false si no alcanzan. |
| `public void Cargar(int monedasGuardadas, int fragmentosGuardados)` | Carga los valores guardados (monedas y fragmentos). |
| `public void CargarInventario(Inventario inventario)` | Reemplaza el inventario (al cargar el progreso guardado). |
| `public void PrepararPartida()` | Se llama al empezar cada partida: reinicia los fragmentos, vuelve a equipar las runas elegidas y, si el Ángel está equipado y hay uno de reserva, empieza con 1 de 3 fragmentos. |
| `public bool Equipar(IEquipable objeto)` | Equipa un objeto si no lo tenía ya. Devuelve si lo logró. |
| `public bool Desequipar(IEquipable objeto)` | Quita un objeto equipado. Devuelve si lo logró. |
| `public T ObtenerEquipado&lt;T&gt;() where T : class, IEquipable` | Busca entre los equipados un objeto de un tipo concreto (por ejemplo RunaEscudo). Devuelve null si no hay ninguno. |
| `public override string ToString()` |  |

### Inventario

*class* · `Dominio/Inventario.cs`

Todo lo que el jugador ha conseguido en la tienda y se guarda entre partidas: personajes, biomas desbloqueados, niveles de habilidad, Ángeles de reserva, runas y qué tiene equipado. Se puede convertir a texto para guardarlo y volver a leerlo.

| Miembro | Descripción |
|---|---|
| `public const string NombreJinete` | Clave del Jinete (siempre disponible). |
| `public const string NombreAndary` | Clave del Dragón Andary. |
| `public const string NombreGorgon` | Clave del Dragón Gorgón. |
| `public const string ClaveTiempo` | Clave del nivel de la habilidad Tiempo. |
| `public const string ClaveDureza` | Clave del nivel de la habilidad Dureza. |
| `public const string NombreRunaEscudo` | Clave de la Runa de Escudo. |
| `public const string NombreRunaImanCodicia` | Clave de la Runa de Imán / Codicia. |
| `public const string NombreRunaDuplicar` | Clave de la Runa x2 (duplicar monedas). |
| `public const string NombreAngel` | Clave del Ángel de reserva (equipado o no). |
| `public const int MaximoAngeles` | Máximo de Ángeles de reserva que se pueden tener. |
| `public int AngelesConsumibles` | Ángeles de reserva (cada partida con el Ángel equipado gasta uno). |
| `public bool TienePersonaje(string nombre)` | True si el jugador ya tiene ese personaje. |
| `public void AgregarPersonaje(string nombre)` | Agrega un personaje comprado al inventario. |
| `public bool TieneBioma(TipoBioma tipo)` | True si el bioma ya está desbloqueado. |
| `public void DesbloquearBioma(TipoBioma tipo)` | Marca un bioma como desbloqueado. |
| `public int NivelHabilidad(string habilidad)` | Nivel guardado de una habilidad (1 si nunca se mejoró). |
| `public bool SubirNivelHabilidad(string habilidad)` | Sube un nivel la habilidad. Devuelve false si ya está en el máximo. |
| `public void AgregarAngel()` | Suma un Ángel de reserva (hasta el máximo). |
| `public bool UsarAngel()` | Gasta un Ángel de reserva. Devuelve false si no hay. |
| `public bool TieneRuna(string runa)` | True si el jugador ya compró esa runa. |
| `public void AgregarRuna(string runa)` | Agrega una runa comprada al inventario. |
| `public bool EstaEquipada(string nombre)` | True si el objeto está marcado como equipado. |
| `public void CambiarEquipada(string nombre, bool equipada)` | Marca o desmarca un objeto como equipado. |
| `public string Serializar()` | Convierte el inventario a texto (para PlayerPrefs). |
| `public static Inventario Deserializar(string texto)` | Lee un inventario guardado. Si el texto no sirve, devuelve uno nuevo. |

## Dominio / Biomas

### Bioma

*abstract class* · `Dominio/Biomas/Bioma.cs`

Clase base abstracta de los biomas del modo Biomas. Cada bioma define su dificultad: velocidad, separación de columnas, enemigos, factor de recarga de las habilidades, recompensa de las ovejas y precio de desbloqueo.

| Miembro | Descripción |
|---|---|
| `public abstract TipoBioma Tipo` | Tipo del bioma (clave para guardarlo). |
| `public abstract string Nombre` | Nombre que se muestra en pantalla. |
| `public abstract int PrecioDesbloqueo` | Monedas para desbloquearlo (0 = incluido). |
| `public abstract ColorRgb ColorFondo` | Color del cielo del bioma. |
| `public virtual float MultiplicadorVelocidad` | Multiplicador de la velocidad de las columnas. |
| `public virtual float FactorVelocidadEnemigo` | Multiplicador de la velocidad de los enemigos. |
| `public virtual float SeparacionColumnas` | Distancia entre columnas. |
| `public virtual int MinColumnasEnemigo` | Mínimo de columnas entre un enemigo y el siguiente. |
| `public virtual int MaxColumnasEnemigo` | Máximo de columnas entre un enemigo y el siguiente. |
| `public virtual float ProbabilidadGrifo` | Probabilidad (0 a 1) de que el enemigo sea el Grifo; si no, es el Goblin. |
| `public virtual float FactorRecarga` | Factor que alarga la recarga de las habilidades (1.0 = normal). |
| `public virtual int RecompensaOveja` | Monedas que da una oveja al explotar. |
| `public bool EstaIncluido` | True si no cuesta nada desbloquearlo. |
| `public override string ToString()` |  |

### CatalogoBiomas

*static class* · `Dominio/Biomas/CatalogoBiomas.cs`

Lista de todos los biomas del juego, en orden de progresión.

| Miembro | Descripción |
|---|---|
| `public static IReadOnlyList&lt;Bioma&gt; Todos` | Todos los biomas, del más fácil al más difícil. |
| `public static Bioma Obtener(TipoBioma tipo)` | Busca un bioma por su tipo (la Sabana si no lo encuentra). |

### Desierto

*class* : Bioma · `Dominio/Biomas/Desierto.cs`

Bioma «Desierto» (extra): cada bioma posterior es más difícil y más caro.

| Miembro | Descripción |
|---|---|
| `public override TipoBioma Tipo` |  |
| `public override string Nombre` |  |
| `public override int PrecioDesbloqueo` |  |
| `public override ColorRgb ColorFondo` |  |
| `public override float MultiplicadorVelocidad` |  |
| `public override float FactorVelocidadEnemigo` |  |
| `public override float SeparacionColumnas` |  |
| `public override int MinColumnasEnemigo` |  |
| `public override int MaxColumnasEnemigo` |  |
| `public override float ProbabilidadGrifo` |  |
| `public override float FactorRecarga` |  |
| `public override int RecompensaOveja` |  |

### Grutas

*class* : Bioma · `Dominio/Biomas/Grutas.cs`

Grutas: bioma avanzado. 40% Grifo, 60% Goblin; recarga +20%.

| Miembro | Descripción |
|---|---|
| `public override TipoBioma Tipo` |  |
| `public override string Nombre` |  |
| `public override int PrecioDesbloqueo` |  |
| `public override ColorRgb ColorFondo` |  |
| `public override float MultiplicadorVelocidad` |  |
| `public override float FactorVelocidadEnemigo` |  |
| `public override float SeparacionColumnas` |  |
| `public override int MinColumnasEnemigo` |  |
| `public override int MaxColumnasEnemigo` |  |
| `public override float ProbabilidadGrifo` |  |
| `public override float FactorRecarga` |  |
| `public override int RecompensaOveja` |  |

### Marino

*class* : Bioma · `Dominio/Biomas/Marino.cs`

Bioma «Marino» (extra): cada bioma posterior es más difícil y más caro.

| Miembro | Descripción |
|---|---|
| `public override TipoBioma Tipo` |  |
| `public override string Nombre` |  |
| `public override int PrecioDesbloqueo` |  |
| `public override ColorRgb ColorFondo` |  |
| `public override float MultiplicadorVelocidad` |  |
| `public override float FactorVelocidadEnemigo` |  |
| `public override float SeparacionColumnas` |  |
| `public override int MinColumnasEnemigo` |  |
| `public override int MaxColumnasEnemigo` |  |
| `public override float ProbabilidadGrifo` |  |
| `public override float FactorRecarga` |  |
| `public override int RecompensaOveja` |  |

### Montanas

*class* : Bioma · `Dominio/Biomas/Montanas.cs`

Montañas: bioma intermedio. Mitad Grifo, mitad Goblin; recarga +10%.

| Miembro | Descripción |
|---|---|
| `public override TipoBioma Tipo` |  |
| `public override string Nombre` |  |
| `public override int PrecioDesbloqueo` |  |
| `public override ColorRgb ColorFondo` |  |
| `public override float MultiplicadorVelocidad` |  |
| `public override float FactorVelocidadEnemigo` |  |
| `public override float SeparacionColumnas` |  |
| `public override int MinColumnasEnemigo` |  |
| `public override int MaxColumnasEnemigo` |  |
| `public override float ProbabilidadGrifo` |  |
| `public override float FactorRecarga` |  |
| `public override int RecompensaOveja` |  |

### Sabana

*class* : Bioma · `Dominio/Biomas/Sabana.cs`

Sabana: bioma inicial y fácil (incluido gratis). Solo aparece el Grifo.

| Miembro | Descripción |
|---|---|
| `public override TipoBioma Tipo` |  |
| `public override string Nombre` |  |
| `public override int PrecioDesbloqueo` |  |
| `public override ColorRgb ColorFondo` |  |

### Selva

*class* : Bioma · `Dominio/Biomas/Selva.cs`

Bioma «Selva» (extra): cada bioma posterior es más difícil y más caro.

| Miembro | Descripción |
|---|---|
| `public override TipoBioma Tipo` |  |
| `public override string Nombre` |  |
| `public override int PrecioDesbloqueo` |  |
| `public override ColorRgb ColorFondo` |  |
| `public override float MultiplicadorVelocidad` |  |
| `public override float FactorVelocidadEnemigo` |  |
| `public override float SeparacionColumnas` |  |
| `public override int MinColumnasEnemigo` |  |
| `public override int MaxColumnasEnemigo` |  |
| `public override float ProbabilidadGrifo` |  |
| `public override float FactorRecarga` |  |
| `public override int RecompensaOveja` |  |

### Taiga

*class* : Bioma · `Dominio/Biomas/Taiga.cs`

Bioma «Taiga» (extra): cada bioma posterior es más difícil y más caro.

| Miembro | Descripción |
|---|---|
| `public override TipoBioma Tipo` |  |
| `public override string Nombre` |  |
| `public override int PrecioDesbloqueo` |  |
| `public override ColorRgb ColorFondo` |  |
| `public override float MultiplicadorVelocidad` |  |
| `public override float FactorVelocidadEnemigo` |  |
| `public override float SeparacionColumnas` |  |
| `public override int MinColumnasEnemigo` |  |
| `public override int MaxColumnasEnemigo` |  |
| `public override float ProbabilidadGrifo` |  |
| `public override float FactorRecarga` |  |
| `public override int RecompensaOveja` |  |

### Tundra

*class* : Bioma · `Dominio/Biomas/Tundra.cs`

Bioma «Tundra» (extra): cada bioma posterior es más difícil y más caro.

| Miembro | Descripción |
|---|---|
| `public override TipoBioma Tipo` |  |
| `public override string Nombre` |  |
| `public override int PrecioDesbloqueo` |  |
| `public override ColorRgb ColorFondo` |  |
| `public override float MultiplicadorVelocidad` |  |
| `public override float FactorVelocidadEnemigo` |  |
| `public override float SeparacionColumnas` |  |
| `public override int MinColumnasEnemigo` |  |
| `public override int MaxColumnasEnemigo` |  |
| `public override float ProbabilidadGrifo` |  |
| `public override float FactorRecarga` |  |
| `public override int RecompensaOveja` |  |

### Volcanes

*class* : Montanas · `Dominio/Biomas/Volcanes.cs`

Volcanes: hereda de Montañas (herencia entre biomas) y lo vuelve más difícil y más caro. El precio escala ×2 respecto a las Montañas.

| Miembro | Descripción |
|---|---|
| `public override TipoBioma Tipo` |  |
| `public override string Nombre` |  |
| `public override int PrecioDesbloqueo` |  |
| `public override ColorRgb ColorFondo` |  |
| `public override float MultiplicadorVelocidad` |  |
| `public override float FactorVelocidadEnemigo` |  |
| `public override float SeparacionColumnas` |  |
| `public override int MinColumnasEnemigo` |  |
| `public override int MaxColumnasEnemigo` |  |
| `public override float ProbabilidadGrifo` |  |
| `public override float FactorRecarga` |  |
| `public override int RecompensaOveja` |  |

## Dominio / Enemigos

### Enemigo

*abstract class* · `Dominio/Enemigos/Enemigo.cs`

Clase base abstracta de los enemigos. Cada enemigo decide qué le hace al jugador cuando lo toca (polimorfismo).

| Miembro | Descripción |
|---|---|
| `public abstract string Nombre` | Nombre del enemigo. |
| `public abstract EfectoContacto AlTocar(EstadoJugador jugador)` | Efecto sobre el jugador al tocarlo. |
| `public override string ToString()` |  |

### Goblin

*class* : Enemigo · `Dominio/Enemigos/Goblin.cs`

Goblin: corre por la parte baja de la pantalla y salta en diagonal hacia la altura media cuando el jugador se acerca. Enseña a no volar siempre pegado al suelo. Al tocar al jugador le hace daño.

| Miembro | Descripción |
|---|---|
| `public override string Nombre` |  |
| `public override EfectoContacto AlTocar(EstadoJugador jugador)` |  |

### Grifo

*class* : Enemigo · `Dominio/Enemigos/Grifo.cs`

Grifo Kivalair: enemigo ladrón que aparece en todos los biomas. Al tocar al jugador le roba 15 monedas (la mitad con la Runa de Codicia).

| Miembro | Descripción |
|---|---|
| `public const int RoboBase` | Monedas que roba normalmente. |
| `public int UltimoRobo` | Monedas que robó en el último contacto. |
| `public override string Nombre` |  |
| `public override EfectoContacto AlTocar(EstadoJugador jugador)` |  |

## Dominio / Habilidades

### Habilidad

*abstract class* : IHabilidad · `Dominio/Habilidades/Habilidad.cs`

Clase base abstracta de las habilidades. Maneja nivel, duración y tiempo de recarga (según la TablaHabilidades); cada habilidad concreta define su efecto y su duración. Es C# puro: no usa Unity, así el juego decide cómo aplicar el efecto.

| Miembro | Descripción |
|---|---|
| `public const int NivelMaximo` | Nivel máximo que puede alcanzar una habilidad. |
| `public string Nombre` | Nombre de la habilidad. |
| `public float MultiplicadorRecarga` | Multiplicador de recarga (lo fija el bioma: 1.0, 1.1, 1.2...). |
| `public int Nivel` | Nivel actual (entre 1 y NivelMaximo). |
| `public abstract float Duracion` | Segundos que dura el efecto (cada habilidad lo define). |
| `public float RecargaTotal` | Segundos de recarga: sale de la tabla por nivel, por el factor del bioma. |
| `public float RecargaRestante` | Segundos que faltan para poder usarla otra vez. |
| `public bool EstaActiva` | True mientras el efecto está en marcha. |
| `public bool EstaLista` | True si no está activa y ya terminó su recarga. |
| `public event Action&lt;Habilidad&gt; OnActivada` | Evento: se activó la habilidad. |
| `public event Action&lt;Habilidad&gt; OnLista` | Evento: terminó la recarga y ya se puede usar. |
| `protected Habilidad(string nombre) : this(nombre, TablaHabilidades.NivelMinimo)` | Crea una habilidad de nivel 1. |
| `protected Habilidad(string nombre, int nivel)` | Crea una habilidad con el nivel indicado (sobrecarga). |
| `public bool Activar()` | Activa la habilidad si está lista. Devuelve si lo logró. |
| `public void Actualizar(float deltaTime)` | Avanza el tiempo: cuenta la duración y luego la recarga. |
| `public void SubirNivel()` | Sube un nivel (hasta el máximo). |
| `protected virtual void AlActivar()` | Gancho: lo que ocurre al activarse (las hijas pueden sobrescribirlo). |
| `protected virtual void AlTerminar()` | Gancho: lo que ocurre al terminar el efecto. |
| `public override string ToString()` |  |

### HabilidadDureza

*class* : Habilidad · `Dominio/Habilidades/HabilidadDureza.cs`

Habilidad del Dragón Gorgón (y de la Runa de Escudo): un escudo breve durante el cual los obstáculos no le hacen nada. Más nivel = escudo más largo, más golpes de columna resistidos y más protección tras el golpe.

| Miembro | Descripción |
|---|---|
| `public HabilidadDureza() : base("Dureza")` | Crea la habilidad en nivel 1. |
| `public HabilidadDureza(int nivel) : base("Dureza", nivel)` | Crea la habilidad con un nivel dado. |
| `public override float Duracion` | Duración del escudo según la tabla (3 s a 7 s). |
| `public bool EsInmune` | True mientras el escudo está activo. |
| `public int GolpesResistidos` | Golpes de columna extra que resiste el dragón (1 a 3). |
| `public float InvulnerabilidadTrasGolpe` | Segundos de protección tras resistir un golpe. |

### HabilidadTiempo

*class* : Habilidad · `Dominio/Habilidades/HabilidadTiempo.cs`

Habilidad del Dragón Andary: reduce el tiempo a la mitad (x0.5) mientras está activa. El juego lee EscalaTiempo y la aplica.

| Miembro | Descripción |
|---|---|
| `public HabilidadTiempo() : base("Tiempo")` | Crea la habilidad en nivel 1. |
| `public HabilidadTiempo(int nivel) : base("Tiempo", nivel)` | Crea la habilidad con un nivel dado. |
| `public override float Duracion` | Duración según la tabla (2.5 s a 5 s). |
| `public float EscalaTiempo` | Factor de tiempo: 0.5 mientras está activa, 1 normal. |

### IHabilidad

*interface* · `Dominio/Habilidades/IHabilidad.cs`

Contrato que cumple toda habilidad del juego: se puede activar, tiene nivel y un tiempo de recarga.

### TablaHabilidades

*static class* · `Dominio/Habilidades/TablaHabilidades.cs`

Tabla de niveles de las habilidades (decisión final del equipo): recarga, duración del efecto de Tiempo y de Escudo, golpes de columna que resiste el Dragón de Dureza y precio de cada mejora. Todos los datos viven aquí para ajustarlos en un solo lugar.

| Miembro | Descripción |
|---|---|
| `public const int NivelMinimo` | Nivel inicial de toda habilidad. |
| `public const int NivelMaximo` | Nivel máximo de toda habilidad. |
| `public static float Recarga(int nivel)` | Segundos de recarga a ese nivel. |
| `public static float DuracionTiempo(int nivel)` | Segundos que dura la habilidad Tiempo (Andary). |
| `public static float DuracionEscudo(int nivel)` | Segundos que dura el escudo (Dureza y Runa de Escudo). |
| `public static int GolpesResistidos(int nivel)` | Golpes de columna extra que resiste el Dragón de Dureza. |
| `public static float InvulnerabilidadTrasGolpe(int nivel)` | Segundos de protección después de resistir un golpe. |
| `public static int PrecioDeNivel(int nivel)` | Monedas que cuesta subir la habilidad hasta ese nivel. |

## Dominio / Modos

### ModoBiomas

*class* : ModoJuego · `Dominio/Modos/ModoBiomas.cs`

Modo Biomas: el jugador elige un bioma desbloqueado y juega sin final. El bioma fija la dificultad (velocidad, enemigos, recarga de habilidades) y las recompensas de las ovejas. Aparecen enemigos según el bioma.

| Miembro | Descripción |
|---|---|
| `public Bioma Bioma` | Bioma en el que se juega. |
| `public ModoBiomas(Bioma bioma)` |  |
| `public override string Nombre` |  |
| `public override float MultiplicadorVelocidad` |  |
| `public override float SeparacionColumnas` |  |
| `public override bool HayEnemigos` |  |
| `public override int MinColumnasEnemigo` |  |
| `public override int MaxColumnasEnemigo` |  |
| `public override float ProbabilidadGrifo` |  |
| `public override float FactorVelocidadEnemigo` |  |
| `public override bool HayOvejas` |  |
| `public override int RecompensaOveja` |  |
| `public override float FactorRecarga` |  |
| `public override ColorRgb ColorFondo` |  |
| `public override string NombreFondo` |  |
| `public override string TextoProgreso()` |  |

### ModoInfinito

*class* : ModoJuego · `Dominio/Modos/ModoInfinito.cs`

Modo Infinito: no tiene final. El progreso se muestra con los puntos (obstáculos superados) y las monedas. Cada cierto número de puntos sube la dificultad: más velocidad, columnas más juntas y enemigos más frecuentes y más rápidos (con topes para que no sea imposible).

| Miembro | Descripción |
|---|---|
| `public const int PuntosPorEscalon` | Puntos que hay que sumar para subir un escalón de dificultad. |
| `public override string Nombre` |  |
| `public override float MultiplicadorVelocidad` |  |
| `public override float SeparacionColumnas` |  |
| `public override bool HayEnemigos` |  |
| `public override int MinColumnasEnemigo` |  |
| `public override int MaxColumnasEnemigo` |  |
| `public override float ProbabilidadGrifo` |  |
| `public override float FactorVelocidadEnemigo` |  |
| `public override bool HayOvejas` |  |
| `public override string TextoProgreso()` |  |

### ModoJuego

*abstract class* · `Dominio/Modos/ModoJuego.cs`

Clase base abstracta de los modos de juego (Infinito, Niveles, Biomas). Lleva la cuenta del progreso y le dice al juego qué dificultad usar: velocidad, separación de columnas, enemigos y ovejas. Cada modo sobrescribe lo que cambia.

| Miembro | Descripción |
|---|---|
| `public const float VelocidadBase` | Velocidad base de las columnas (unidades por segundo). |
| `public abstract string Nombre` | Nombre del modo. |
| `public int Puntos` | Obstáculos superados en la partida. |
| `public int MonedasRecogidas` | Monedas recogidas en la partida. |
| `public virtual bool HaTerminado` | Indica si el modo ya terminó (los finitos lo sobrescriben). |
| `public virtual float MultiplicadorVelocidad` | Multiplicador de la velocidad de los obstáculos (1 = normal). |
| `public virtual float SeparacionColumnas` | Distancia entre columnas. |
| `public virtual bool HayEnemigos` | True si en este modo aparecen enemigos. |
| `public virtual int MinColumnasEnemigo` | Mínimo de columnas entre un enemigo y el siguiente. |
| `public virtual int MaxColumnasEnemigo` | Máximo de columnas entre un enemigo y el siguiente. |
| `public virtual float ProbabilidadGrifo` | Probabilidad (0 a 1) de que el enemigo sea el Grifo; si no, el Goblin. |
| `public virtual float FactorVelocidadEnemigo` | Multiplicador de la velocidad propia de los enemigos. |
| `public virtual bool HayOvejas` | True si en este modo aparecen ovejas. |
| `public virtual int RecompensaOveja` | Monedas que da una oveja al explotar. |
| `public virtual float FactorRecarga` | Factor que alarga la recarga de las habilidades (1 = normal). |
| `public virtual ColorRgb ColorFondo` | Color del cielo del modo. |
| `public virtual string NombreFondo` | Nombre del fondo (se busca como Resources/Sprites/fondo_NOMBRE). |
| `public float VelocidadEnemigo` | Velocidad propia de los enemigos (unidades por segundo). |
| `public event Action OnProgresoCambiado` | Evento: cambió el progreso (puntos, monedas o nivel). |
| `public void RegistrarObstaculo()` | Suma un obstáculo superado. |
| `public void RegistrarMoneda(int cantidad)` | Suma monedas recogidas en esta partida. |
| `protected virtual void AlRegistrarObstaculo()` | Gancho para que cada modo reaccione al superar un obstáculo. |
| `protected void NotificarProgreso()` | Avisa a quien escuche que el progreso cambió. |
| `public abstract string TextoProgreso()` | Texto de progreso que se muestra en pantalla (polimorfismo). |
| `public override string ToString()` |  |

### ModoNiveles

*class* : ModoJuego · `Dominio/Modos/ModoNiveles.cs`

Modo Niveles (finito): el jugador recorre las capas de la atmósfera, de la Tierra a la Galaxia. Muestra el nombre del nivel y el porcentaje de la etapa. Al completar el último nivel el modo termina.

| Miembro | Descripción |
|---|---|
| `public override string Nombre` |  |
| `public Nivel NivelActual` | Nivel en el que se encuentra el jugador. |
| `public int NumeroNivel` | Número del nivel actual (empieza en 1). |
| `public int TotalNiveles` | Cuántos niveles tiene el modo. |
| `public int PorcentajeNivel` | Porcentaje (0 a 100) de la etapa actual. |
| `public override bool HaTerminado` | Termina cuando se completa el último nivel. |
| `public override float MultiplicadorVelocidad` | La velocidad de los obstáculos depende del nivel actual. |
| `public override ColorRgb ColorFondo` | El cielo cambia de color con cada nivel. |
| `public override string NombreFondo` | Fondo del nivel actual (Resources/Sprites/fondo_tierra, etc.). |
| `public event Action&lt;Nivel&gt; OnNivelCambiado` | Evento: el jugador pasó a un nivel nuevo. |
| `public ModoNiveles() : this(CrearNivelesPorDefecto())` | Crea el modo con los siete niveles de la atmósfera. |
| `public ModoNiveles(IEnumerable&lt;Nivel&gt; niveles)` | Crea el modo con una lista de niveles propia (sobrecarga). |
| `protected override void AlRegistrarObstaculo()` | Cada obstáculo superado avanza la etapa; al llenarla, pasa de nivel. |
| `public void SaltarNivel()` | Completa el nivel actual de golpe (se usa para probar). |
| `public override string TextoProgreso()` |  |

## Dominio / Niveles

### ColorRgb

*readonly struct* · `Dominio/Niveles/ColorRgb.cs`

Color de fondo de un nivel (rojo, verde y azul entre 0 y 1). Es un struct (tipo por valor) y así el dominio no depende de UnityEngine.

| Miembro | Descripción |
|---|---|
| `public float R` | Componente roja (0 a 1). |
| `public float G` | Componente verde (0 a 1). |
| `public float B` | Componente azul (0 a 1). |
| `public ColorRgb(float r, float g, float b)` |  |
| `public override string ToString()` |  |

### Estratosfera

*class* : Nivel · `Dominio/Niveles/Estratosfera.cs`

Nivel «Estratosfera» del modo Niveles.

| Miembro | Descripción |
|---|---|
| `public override string Nombre` |  |
| `public override int ObstaculosParaCompletar` |  |
| `public override ColorRgb ColorFondo` |  |
| `public override float MultiplicadorVelocidad` |  |

### Exosfera

*class* : Nivel · `Dominio/Niveles/Exosfera.cs`

Nivel «Exosfera» del modo Niveles.

| Miembro | Descripción |
|---|---|
| `public override string Nombre` |  |
| `public override int ObstaculosParaCompletar` |  |
| `public override ColorRgb ColorFondo` |  |
| `public override float MultiplicadorVelocidad` |  |

### Galaxia

*class* : Nivel · `Dominio/Niveles/Galaxia.cs`

Nivel «Galaxia» del modo Niveles.

| Miembro | Descripción |
|---|---|
| `public override string Nombre` |  |
| `public override int ObstaculosParaCompletar` |  |
| `public override ColorRgb ColorFondo` |  |
| `public override float MultiplicadorVelocidad` |  |

### Mesosfera

*class* : Nivel · `Dominio/Niveles/Mesosfera.cs`

Nivel «Mesosfera» del modo Niveles.

| Miembro | Descripción |
|---|---|
| `public override string Nombre` |  |
| `public override int ObstaculosParaCompletar` |  |
| `public override ColorRgb ColorFondo` |  |
| `public override float MultiplicadorVelocidad` |  |

### Nivel

*abstract class* · `Dominio/Niveles/Nivel.cs`

Clase base abstracta de los niveles del modo Niveles (capas de la atmósfera). Cada nivel define su nombre, cuántos obstáculos hay que superar para completarlo, su color de fondo y qué tan rápido avanzan los obstáculos.

| Miembro | Descripción |
|---|---|
| `public abstract string Nombre` | Nombre del nivel que se muestra en pantalla. |
| `public abstract int ObstaculosParaCompletar` | Obstáculos que hay que superar para completar el nivel. |
| `public abstract ColorRgb ColorFondo` | Color del fondo (cielo) del nivel. |
| `public virtual float MultiplicadorVelocidad` | Multiplicador de la velocidad de los obstáculos (1 = normal). |
| `public override string ToString()` |  |

### Termosfera

*class* : Nivel · `Dominio/Niveles/Termosfera.cs`

Nivel «Termosfera» del modo Niveles.

| Miembro | Descripción |
|---|---|
| `public override string Nombre` |  |
| `public override int ObstaculosParaCompletar` |  |
| `public override ColorRgb ColorFondo` |  |
| `public override float MultiplicadorVelocidad` |  |

### Tierra

*class* : Nivel · `Dominio/Niveles/Tierra.cs`

Nivel «Tierra» del modo Niveles.

| Miembro | Descripción |
|---|---|
| `public override string Nombre` |  |
| `public override int ObstaculosParaCompletar` |  |
| `public override ColorRgb ColorFondo` |  |
| `public override float MultiplicadorVelocidad` |  |

### Troposfera

*class* : Nivel · `Dominio/Niveles/Troposfera.cs`

Nivel «Troposfera» del modo Niveles.

| Miembro | Descripción |
|---|---|
| `public override string Nombre` |  |
| `public override int ObstaculosParaCompletar` |  |
| `public override ColorRgb ColorFondo` |  |
| `public override float MultiplicadorVelocidad` |  |

## Dominio / Objetos

### Angel

*class* : ObjetoJuego, IEquipable · `Dominio/Objetos/Angel.cs`

Ángel: objeto equipable que funciona como un tótem. Con 3 fragmentos revive al jugador cuando muere; si falta un fragmento, el jugador puede responder una pregunta simple de POO para completarlo. Se consigue en la tienda y en los biomas (T-B).

| Miembro | Descripción |
|---|---|
| `public const int FragmentosNecesarios` | Fragmentos necesarios para formar el tótem. |
| `public Angel() : base(` | Crea el Ángel (disponible en tienda y biomas). |
| `public bool PuedeRevivir(EstadoJugador jugador)` | True si el jugador ya tiene los 3 fragmentos. |
| `public bool PuedeRevivirConPregunta(EstadoJugador jugador)` | True si falta exactamente un fragmento (se puede ganar con la pregunta). |
| `public bool Consumir(EstadoJugador jugador)` | Gasta los fragmentos al revivir. Devuelve false si no alcanzan. |
| `public override void AlRecoger(EstadoJugador jugador)` | Recoger el Ángel en un bioma da un fragmento. |
| `public void AlEquipar(EstadoJugador jugador)` | El Ángel no necesita preparar nada al equiparse. |
| `public void AlDesequipar(EstadoJugador jugador)` | El Ángel no necesita limpiar nada al quitarse. |

### IEquipable

*interface* · `Dominio/Objetos/IEquipable.cs`

Contrato de los objetos que el jugador puede equipar desde el menú (Ángel, Oveja, Runas).

### Moneda

*class* : ObjetoJuego · `Dominio/Objetos/Moneda.cs`

Moneda recogible: al tomarla suma monedas al jugador.

| Miembro | Descripción |
|---|---|
| `public int Valor` | Cuántas monedas vale esta pieza. |
| `public Moneda() : this(1)` | Crea una moneda de valor 1. |
| `public Moneda(int valor) : base("Moneda", "Moneda del reino", 0, OrigenObjeto.Biomas)` | Crea una moneda con el valor indicado (sobrecarga). |
| `public override void AlRecoger(EstadoJugador jugador)` | Suma el valor (con el multiplicador activo) al jugador. |

### ObjetoJuego

*abstract class* · `Dominio/Objetos/ObjetoJuego.cs`

Clase base abstracta de todo objeto del juego: monedas, Ángel, Oveja, runas. Cada objeto define qué pasa al recogerlo.

| Miembro | Descripción |
|---|---|
| `public string Nombre` | Nombre del objeto. |
| `public string Descripcion` | Descripción corta para mostrar en la tienda. |
| `public int Precio` | Precio en monedas (0 si no se vende). |
| `public OrigenObjeto Origen` | Dónde se puede conseguir el objeto. |
| `protected ObjetoJuego(string nombre, string descripcion, int precio, OrigenObjeto origen)` |  |
| `public bool EnTienda` | Indica si se vende en la tienda. |
| `public bool EnBiomas` | Indica si aparece en los biomas. |
| `public abstract void AlRecoger(EstadoJugador jugador)` | Efecto de recoger el objeto (cada hijo lo define). |
| `public override string ToString()` |  |

### Oveja

*class* : ObjetoJuego · `Dominio/Objetos/Oveja.cs`

Oveja: aparece en los biomas (y en el modo Infinito). Si el jugador lleva un dragón, la quema y tras unos segundos explota como palomita y da monedas. El Jinete no tiene llama: para él la oveja es una «bomba de monedas» que explota al tocarla y da la mitad de monedas.

| Miembro | Descripción |
|---|---|
| `public int Recompensa` | Monedas que da al explotar. |
| `public Oveja() : this(5)` | Crea una oveja con la recompensa base (5 monedas). |
| `public Oveja(int recompensa) : base("Oveja", "Al quemarla explota como palomita y da monedas.", 0, OrigenObjeto.Biomas)` | Crea una oveja con la recompensa del bioma (sobrecarga). |
| `public static bool PuedeQuemarla(Personaje personaje)` | Solo los dragones queman ovejas; el Jinete no. |
| `public int RecompensaPara(Personaje personaje)` | Monedas que da según quién la hace explotar: la recompensa completa con un dragón (quemándola) y la mitad con el Jinete (bomba de monedas). |
| `public int Explotar(EstadoJugador jugador, Personaje personaje)` | La oveja explota y suma monedas al jugador (con el multiplicador de monedas activo). Devuelve cuántas monedas ganó de verdad. |
| `public override void AlRecoger(EstadoJugador jugador)` | Al explotar la oveja suma su recompensa al jugador. |

### Runa

*abstract class* : ObjetoJuego, IEquipable · `Dominio/Objetos/Runa.cs`

Clase base abstracta de las runas equipables (se compran en la tienda). Cada runa define su efecto al equiparse.

| Miembro | Descripción |
|---|---|
| `public int Nivel` | Nivel de la runa (1 a 5). |
| `protected Runa(string nombre, string descripcion, int precio, int nivel)` |  |
| `public override void AlRecoger(EstadoJugador jugador)` | Las runas no se recogen en el mundo: se compran. |
| `public virtual void AlEquipar(EstadoJugador jugador)` | Efecto al equipar la runa (las hijas lo sobrescriben). |
| `public virtual void AlDesequipar(EstadoJugador jugador)` | Efecto al quitar la runa (las hijas lo sobrescriben). |

### RunaDuplicarMonedas

*class* : Runa · `Dominio/Objetos/RunaDuplicarMonedas.cs`

Runa x2 (duplicar monedas): mientras está equipada, cada moneda que el jugador recoge vale el doble (monedas del hueco, oveja y bomba de monedas). Usa el multiplicador de monedas del EstadoJugador.

| Miembro | Descripción |
|---|---|
| `public const int PrecioBase` | Precio en la tienda. |
| `public const int Multiplicador` | Multiplicador que aplica mientras está equipada. |
| `public RunaDuplicarMonedas() : base("Runa x2", "Duplica las monedas que recoges.", PrecioBase, 1)` | Crea la runa x2. |
| `public override void AlEquipar(EstadoJugador jugador)` | Al equiparla, las monedas valen el doble. |
| `public override void AlDesequipar(EstadoJugador jugador)` | Al quitarla, las monedas vuelven a valer lo normal. |

### RunaEscudo

*class* : Runa · `Dominio/Objetos/RunaEscudo.cs`

Runa de Escudo: otorga un escudo temporal que el jugador activa con la tecla Q. Usa la misma habilidad de Dureza (composición), con su propia recarga y su propio nivel.

| Miembro | Descripción |
|---|---|
| `public const int PrecioBase` | Precio en la tienda. |
| `public HabilidadDureza Escudo` | Escudo que activa la runa. |
| `public RunaEscudo() : this(1)` | Crea la runa en nivel 1. |
| `public RunaEscudo(int nivel) : base("Runa de Escudo", "Escudo temporal que activas con la tecla Q.", PrecioBase, nivel)` | Crea la runa con el nivel indicado (sobrecarga). |

### RunaImanCodicia

*class* : Runa · `Dominio/Objetos/RunaImanCodicia.cs`

Runa de Imán / Codicia: atrae las monedas cercanas y reduce a la mitad lo que roba el Grifo.

| Miembro | Descripción |
|---|---|
| `public const int PrecioBase` | Precio en la tienda. |
| `public const float RadioIman` | Distancia a la que atrae las monedas. |
| `public const float FactorRobo` | Fracción de lo robado que se queda el Grifo (50%). |
| `public RunaImanCodicia() : base("Runa de Imán / Codicia", "Atrae monedas y reduce el robo del Grifo a la mitad.", PrecioBase, 1)` |  |
| `public override void AlEquipar(EstadoJugador jugador)` |  |
| `public override void AlDesequipar(EstadoJugador jugador)` |  |

## Dominio / Personajes

### Dragon

*abstract class* : Personaje · `Dominio/Personajes/Dragon.cs`

Clase base abstracta de los dragones. Hereda de Personaje y agrega una habilidad (composición: el dragón TIENE una Habilidad).

| Miembro | Descripción |
|---|---|
| `public Habilidad Habilidad` | Habilidad propia del dragón. |
| `public virtual float SegundosInvulnerableTrasGolpe` | Segundos de protección después de resistir un golpe. |
| `protected Dragon(string nombre, Habilidad habilidad) : this(nombre, habilidad, 1)` | Crea un dragón con una vida. |
| `protected Dragon(string nombre, Habilidad habilidad, int vidas) : base(nombre, vidas)` | Crea un dragón con las vidas indicadas (sobrecarga). |
| `public override bool TieneHabilidad` | Todo dragón tiene habilidad (sobrescribe a Personaje). |
| `public override void UsarHabilidad()` | Activa la habilidad del dragón (polimorfismo). |
| `public void Actualizar(float deltaTime)` | Hace avanzar el tiempo de la habilidad. |
| `public override string ToString()` |  |

### DragonAndary

*class* : Dragon · `Dominio/Personajes/DragonAndary.cs`

Dragón Andary: su habilidad es manipular el tiempo [Tiempo].

| Miembro | Descripción |
|---|---|
| `public HabilidadTiempo Tiempo` | Su habilidad, ya tipada como HabilidadTiempo. |
| `public DragonAndary() : this(1)` | Crea a Andary con la habilidad en nivel 1. |
| `public DragonAndary(int nivelHabilidad) : this(new HabilidadTiempo(nivelHabilidad))` | Crea a Andary con la habilidad en el nivel indicado. |
| `public override string Rol` |  |

### DragonGorgon

*class* : Dragon · `Dominio/Personajes/DragonGorgon.cs`

Dragón Gorgón [Dureza]: escudo temporal activable y resistencia a los golpes de columna. Tiene 1 vida más un «corazón» extra por cada golpe que resiste su nivel de Dureza (1 golpe a nivel 1, 3 golpes a nivel 5).

| Miembro | Descripción |
|---|---|
| `public HabilidadDureza Dureza` | Su habilidad, ya tipada como HabilidadDureza. |
| `public override float SegundosInvulnerableTrasGolpe` | Segundos de protección tras resistir un golpe (sube con el nivel). |
| `public DragonGorgon() : this(1)` | Crea al Gorgón con la habilidad en nivel 1. |
| `public DragonGorgon(int nivelHabilidad) : this(new HabilidadDureza(nivelHabilidad))` | Crea al Gorgón con la habilidad en el nivel indicado. |
| `public override string Rol` |  |

### Jinete

*class* : Personaje · `Dominio/Personajes/Jinete.cs`

El jinete: personaje que lleva el nombre del usuario. No tiene habilidad especial [SH], así que usa el comportamiento por defecto heredado de Personaje.

| Miembro | Descripción |
|---|---|
| `public Jinete(string nombreUsuario) : base(nombreUsuario)` | Crea un jinete con el nombre del usuario y una vida. |
| `public Jinete(string nombreUsuario, int vidas) : base(nombreUsuario, vidas)` | Crea un jinete con el nombre del usuario y vidas personalizadas. |
| `public override string Rol` | Rol de esta clase. |

### Personaje

*abstract class* · `Dominio/Personajes/Personaje.cs`

Clase base abstracta de todo personaje jugable (jinete o dragón). No se puede instanciar directamente: cada tipo de personaje la hereda y define su propio rol y habilidad.

| Miembro | Descripción |
|---|---|
| `public string Nombre` | Nombre del personaje. No puede estar vacío. |
| `public int Vidas` | Vidas actuales (solo lectura desde fuera). |
| `public int VidasMaximas` | Vidas con las que empieza el personaje. |
| `public bool EstaVivo` | Indica si todavía le quedan vidas. |
| `public abstract string Rol` | Rol del personaje (cada clase hija lo define). |
| `public virtual bool TieneHabilidad` | Por defecto un personaje no tiene habilidad. |
| `public event Action&lt;Personaje&gt; OnMuerte` | Evento: avisa cuando el personaje pierde su última vida. |
| `protected Personaje(string nombre) : this(nombre, 1)` | Constructor con una vida por defecto. |
| `protected Personaje(string nombre, int vidas)` | Constructor con vidas personalizadas (sobrecarga). |
| `public void RecibirGolpe()` | Recibe un golpe de 1 de daño (sobrecarga sin parámetros). |
| `public void RecibirGolpe(int dano)` | Recibe un golpe con el daño indicado (sobrecarga con parámetro). |
| `public void Revivir()` | Vuelve a la vida con 1 vida (lo usa el Ángel al revivir). |
| `public virtual void UsarHabilidad()` | Activa la habilidad del personaje. Por defecto no hace nada; los dragones lo sobrescriben (polimorfismo). |
| `public override string ToString()` | Texto con los datos principales del personaje. |

## Dominio / Tienda

### ArticuloAngel

*class* : ArticuloTienda · `Dominio/Tienda/ArticuloAngel.cs`

Ángel de reserva (consumible): si se equipa, la partida empieza con 1 de 3 fragmentos. Se puede comprar varias veces; se usa uno por partida.

| Miembro | Descripción |
|---|---|
| `public const int PrecioAngel` | Precio en monedas. |
| `public override string Nombre` |  |
| `public override string Descripcion` |  |
| `public override int Precio(EstadoJugador jugador)` |  |
| `public override bool YaAdquirido(EstadoJugador jugador)` |  |
| `public override string Detalle(EstadoJugador jugador)` |  |
| `protected override void Aplicar(EstadoJugador jugador)` | Efecto de la compra de este artículo. |

### ArticuloBioma

*class* : ArticuloTienda · `Dominio/Tienda/ArticuloBioma.cs`

Desbloqueo de un bioma con monedas (se compra una sola vez).

| Miembro | Descripción |
|---|---|
| `public Bioma Bioma` | Bioma que se desbloquea. |
| `public ArticuloBioma(Bioma bioma)` |  |
| `public override string Nombre` |  |
| `public override string Descripcion` |  |
| `public override int Precio(EstadoJugador jugador)` |  |
| `public override bool YaAdquirido(EstadoJugador jugador)` |  |
| `protected override void Aplicar(EstadoJugador jugador)` | Efecto de la compra de este artículo. |

### ArticuloMejora

*class* : ArticuloTienda · `Dominio/Tienda/ArticuloMejora.cs`

Mejora de una habilidad (Tiempo, Dureza o Runa de Escudo). Sube un nivel cada vez que se compra; el precio sale de la tabla de habilidades y solo se puede comprar si el jugador ya tiene el personaje o la runa.

| Miembro | Descripción |
|---|---|
| `public ArticuloMejora(string claveHabilidad, string nombre, Func&lt;EstadoJugador, bool&gt; requisito)` |  |
| `public override string Nombre` |  |
| `public override string Descripcion` |  |
| `public override ResultadoCompra ResultadoSiAdquirido` |  |
| `public override bool Disponible(EstadoJugador jugador)` |  |
| `public override bool YaAdquirido(EstadoJugador jugador)` |  |
| `public override int Precio(EstadoJugador jugador)` |  |
| `public override string Detalle(EstadoJugador jugador)` |  |
| `protected override void Aplicar(EstadoJugador jugador)` | Efecto de la compra de este artículo. |

### ArticuloPersonaje

*class* : ArticuloTienda · `Dominio/Tienda/ArticuloPersonaje.cs`

Un personaje que se compra una sola vez (Dragón Andary o Gorgón).

| Miembro | Descripción |
|---|---|
| `public ArticuloPersonaje(string clave, string nombre, int precio, string descripcion)` |  |
| `public override string Nombre` |  |
| `public override string Descripcion` |  |
| `public override int Precio(EstadoJugador jugador)` |  |
| `public override bool YaAdquirido(EstadoJugador jugador)` |  |
| `protected override void Aplicar(EstadoJugador jugador)` | Efecto de la compra de este artículo. |

### ArticuloRuna

*class* : ArticuloTienda · `Dominio/Tienda/ArticuloRuna.cs`

Una runa equipable que se compra una sola vez.

| Miembro | Descripción |
|---|---|
| `public ArticuloRuna(string clave, string nombre, int precio, string descripcion)` |  |
| `public override string Nombre` |  |
| `public override string Descripcion` |  |
| `public override int Precio(EstadoJugador jugador)` |  |
| `public override bool YaAdquirido(EstadoJugador jugador)` |  |
| `protected override void Aplicar(EstadoJugador jugador)` | Efecto de la compra de este artículo. |

### ArticuloTienda

*abstract class* · `Dominio/Tienda/ArticuloTienda.cs`

Clase base abstracta de todo lo que se vende: personajes, mejoras de habilidad, runas, Ángeles y biomas. Comprar() es un método plantilla: valida, cobra y luego cada artículo aplica su propio efecto.

| Miembro | Descripción |
|---|---|
| `public abstract string Nombre` | Nombre que se muestra. |
| `public abstract string Descripcion` | Descripción corta del efecto. |
| `public abstract int Precio(EstadoJugador jugador)` | Precio actual para este jugador (las mejoras suben de precio). |
| `public abstract bool YaAdquirido(EstadoJugador jugador)` | True si ya no se puede comprar porque ya se tiene. |
| `protected abstract void Aplicar(EstadoJugador jugador)` | Efecto de la compra (cada artículo lo define). |
| `public virtual bool Disponible(EstadoJugador jugador)` | True si el jugador cumple los requisitos para comprarlo. |
| `public virtual ResultadoCompra ResultadoSiAdquirido` | Resultado que se devuelve cuando el artículo ya está adquirido. |
| `public virtual string Detalle(EstadoJugador jugador)` | Texto extra que depende del jugador (por ejemplo el nivel de la mejora). |
| `public ResultadoCompra Comprar(EstadoJugador jugador)` | Intenta comprar el artículo. |
| `public override string ToString()` |  |

### Tienda

*class* · `Dominio/Tienda/Tienda.cs`

La tienda del juego (singleton): tiene el catálogo con los precios de la decisión final del equipo y compra artículos con las monedas del jugador.

| Miembro | Descripción |
|---|---|
| `public const int PrecioAndary` | Precio del Dragón Andary. |
| `public const int PrecioGorgon` | Precio del Dragón Gorgón. |
| `public static Tienda Instancia` | Única instancia de la tienda. |
| `public IReadOnlyList&lt;ArticuloTienda&gt; Catalogo` | Todo lo que se vende, en el orden en que se muestra. |
| `public ResultadoCompra Comprar(ArticuloTienda articulo, EstadoJugador jugador)` | Compra un artículo con las monedas del jugador. |

## Datos

### BancoPreguntas

*class* · `Datos/BancoPreguntas.cs`

Banco de preguntas de POO (singleton). Entrega una pregunta aleatoria cuando el jugador tiene 2 de los 3 fragmentos del Ángel.

| Miembro | Descripción |
|---|---|
| `public static BancoPreguntas Instancia` | Única instancia del banco. |
| `public int Cantidad` | Cuántas preguntas hay cargadas. |
| `public PreguntaPOO ObtenerAleatoria()` | Devuelve una pregunta al azar. |
| `public PreguntaPOO Obtener(int indice)` | Devuelve la pregunta de una posición (útil para pruebas). |

### Bitacora

*class* · `Datos/Bitacora.cs`

Escribe en un archivo de texto la bitácora de sesiones (usuario, hora de entrada, hora de salida y permanencia).

| Miembro | Descripción |
|---|---|
| `public string Ruta` | Ruta del archivo de bitácora. |
| `public string UltimoError` | Mensaje del último error de escritura (vacío si no hubo). |
| `public Bitacora(string ruta)` |  |
| `public bool Registrar(SesionUsuario sesion)` | Agrega una línea con los datos de la sesión. Devuelve true si se pudo escribir, false si hubo un error de archivo. |

### Persistencia

*static class* · `Datos/Persistencia.cs`

Guarda y carga el progreso del jugador con PlayerPrefs: monedas, inventario (lo comprado en la tienda) y récord del modo Infinito.

| Miembro | Descripción |
|---|---|
| `public static void Cargar(EstadoJugador jugador)` | Carga monedas e inventario guardados en el jugador. |
| `public static void Guardar(EstadoJugador jugador)` | Guarda monedas e inventario del jugador. |
| `public static int CargarRecordInfinito()` | Récord guardado del modo Infinito. |
| `public static bool GuardarRecordInfinito(int puntos)` | Guarda el récord solo si supera al anterior. Devuelve si es nuevo récord. |
| `public static void BorrarTodo()` | Borra todo el progreso guardado (útil para pruebas). |

### PreguntaPOO

*class* · `Datos/PreguntaPOO.cs`

Pregunta de opción múltiple sobre Programación Orientada a Objetos. Se usa para ganar el fragmento que falta del Ángel.

| Miembro | Descripción |
|---|---|
| `public string Texto` | Enunciado de la pregunta. |
| `public int IndiceCorrecto` | Posición (desde 0) de la respuesta correcta. |
| `public int CantidadOpciones` | Cuántas opciones tiene la pregunta. |
| `public PreguntaPOO(string texto, string[] opciones, int indiceCorrecto)` |  |
| `public string ObtenerOpcion(int indice)` | Devuelve el texto de una opción. |
| `public bool EsCorrecta(int indiceElegido)` | Indica si la opción elegida es la correcta. |
| `public override string ToString()` |  |

### SesionJuego

*static class* · `Datos/SesionJuego.cs`

Datos que viajan entre escenas (login → menú → juego). Es una clase estática: existe una sola vez y no hace falta ponerla en ningún objeto.

| Miembro | Descripción |
|---|---|
| `public static EstadoJugador Jugador` | Estado del jugador (monedas, inventario, personaje elegido...). |
| `public static TipoModo ModoSeleccionado` | Modo de juego elegido en el menú. |
| `public static Bioma BiomaSeleccionado` | Bioma elegido para el modo Biomas (Sabana por defecto). |
| `public static string NombreUsuario` | Nombre del usuario (el Jinete lo usa). Lo pone el login. |

### SesionUsuario

*class* · `Datos/SesionUsuario.cs`

Datos de una sesión de uso: quién entró, a qué hora, a qué hora salió y cuánto tiempo permaneció en la aplicación.

| Miembro | Descripción |
|---|---|
| `public string Usuario` | Usuario que inició sesión. |
| `public DateTime HoraEntrada` | Momento en que entró a la aplicación. |
| `public DateTime? HoraSalida` | Momento en que salió (null mientras la sesión sigue abierta). |
| `public bool Cerrada` | True si ya se registró la salida. |
| `public TimeSpan Permanencia` | Tiempo de permanencia (hasta ahora, si la sesión sigue abierta). |
| `public string PermanenciaTexto` | Permanencia como texto HH:MM:SS. |
| `public SesionUsuario(string usuario) : this(usuario, DateTime.Now)` | Abre una sesión con la hora actual como entrada. |
| `public SesionUsuario(string usuario, DateTime horaEntrada)` | Abre una sesión con una hora de entrada dada (sobrecarga). |
| `public void RegistrarSalida()` | Registra la salida con la hora actual. |
| `public void RegistrarSalida(DateTime horaSalida)` | Registra la salida con una hora dada (sobrecarga). |
| `public string ResumenBitacora()` | Línea que se escribe en la bitácora. |
| `public override string ToString()` |  |

## Control

### FormaPlaceholder

*enum* · `Control/ArteJuego.cs`

Forma del dibujo temporal que se usa cuando todavía no hay arte.

Valores: Cuadrado, Circulo

### ArteJuego

*static class* · `Control/ArteJuego.cs`

Entrega los dibujos del juego. Si existe una imagen en Assets/Resources/Sprites/NOMBRE.png la usa; si no, dibuja una figura de color. Así el juego funciona sin arte y se vuelve bonito al soltar los PNG en esa carpeta, sin tocar el código.

| Miembro | Descripción |
|---|---|
| `public static Sprite Cargar(string nombre)` | Carga Resources/Sprites/NOMBRE. Devuelve null si no existe. |
| `public static Sprite Placeholder(FormaPlaceholder forma)` | Figura blanca de 1 x 1 unidad (se tiñe con el color del SpriteRenderer). |
| `public static Vector2 AplicarVisual(GameObject objeto, string nombre, Color colorTemporal, FormaPlaceholder forma, float altura)` | Le pone dibujo a un objeto (el de Resources o el temporal) y lo escala para que mida «altura» unidades de alto. Devuelve el tamaño local del sprite, útil para ajustar el collider. |
| `public static SpriteRenderer CrearHijoVisual(Transform padre, string nombre, float altura)` | Crea un objeto hijo con el dibujo real (si existe) para el dragón, sin alterar su collider. Devuelve null si no hay imagen. |

### AtajosPrueba

*class* : MonoBehaviour · `Control/AtajosPrueba.cs`

TEMPORAL: atajos de teclado para probar sin esperar. Solo funcionan dentro del editor de Unity (no en el ejecutable). 1 = +1 fragmento de Ángel · 3 = +500 monedas · 4 = reiniciar progreso 5 = completar el nivel actual (modo Niveles) 6 = oveja · 7 = Grifo · 8 = Goblin Borrar este script antes de entregar.

### ResultadoLogin

*enum* · `Control/Autenticador.cs`

Resultado de validar el acceso.

Valores: Correcto, CamposVacios, Incorrecto

### Autenticador

*class* · `Control/Autenticador.cs`

Valida el acceso a la aplicación con un usuario y una clave, los mismos para todos los jugadores. Por defecto: jinete / dragon2026.

| Miembro | Descripción |
|---|---|
| `public const string UsuarioPorDefecto` | Usuario válido por defecto. |
| `public const string ClavePorDefecto` | Clave válida por defecto. |
| `public Autenticador() : this(UsuarioPorDefecto, ClavePorDefecto)` | Crea el autenticador con las credenciales por defecto. |
| `public Autenticador(string usuario, string clave)` | Crea el autenticador con credenciales propias (sobrecarga). |
| `public ResultadoLogin Validar(string usuario, string clave)` | Compara lo escrito con las credenciales válidas. El usuario no distingue mayúsculas; la clave sí. |

### DragonController

*class* : MonoBehaviour · `Control/DragonController.cs`

Controla al dragón en la partida: aleteo, límites de pantalla, choques, habilidad del personaje (tecla E), Runa de Escudo (tecla Q), vidas extra del Gorgón, efecto de los enemigos y reaparición al revivir con el Ángel.

| Miembro | Descripción |
|---|---|
| `public Personaje Personaje` | Personaje elegido en el menú (Jinete si se juega sin pasar por él). |
| `public bool TocadoPorEnemigo(Enemigo enemigo)` | Un enemigo toca al dragón. Devuelve true si el contacto contó (y el enemigo desaparece) y false si el dragón estaba protegido. |

### ElementosJuego

*static class* · `Control/ElementosJuego.cs`

Fábrica de los elementos que aparecen durante la partida (enemigos, ovejas y fragmentos de Ángel). Los crea desde código, así no hace falta armar prefabs en el editor.

| Miembro | Descripción |
|---|---|
| `public static EnemigoEnJuego CrearEnemigo(Enemigo enemigo, Vector3 posicion, float velocidad)` | Crea un enemigo que avanza hacia la izquierda. |
| `public static OvejaEnJuego CrearOveja(Vector3 posicion, int recompensa)` | Crea una oveja que avanza con el mundo. |
| `public static FragmentoAngelEnJuego CrearFragmento(Vector3 posicion)` | Crea un fragmento de Ángel que avanza con el mundo. |

### EnemigoEnJuego

*class* : MonoBehaviour · `Control/EnemigoEnJuego.cs`

Comportamiento de un enemigo durante la partida. El Grifo vuela recto; el Goblin corre por abajo y, cuando el dragón se acerca, salta en diagonal hacia la altura media. Al tocar al dragón aplica su efecto.

| Miembro | Descripción |
|---|---|
| `public void Inicializar(Enemigo enemigoDominio, float velocidadAvance)` | Lo llama la fábrica al crear el enemigo. |

### FondoNivel

*class* : MonoBehaviour · `Control/FondoNivel.cs`

Cambia poco a poco el color del cielo (fondo de la cámara) según el modo, el nivel o el bioma. Si existe una imagen en Resources/Sprites/fondo_NOMBRE.png, la dibuja detrás de todo. Va en el objeto Main Camera.

### FragmentoAngelEnJuego

*class* : MonoBehaviour · `Control/FragmentoAngelEnJuego.cs`

Fragmento de Ángel que viaja con el mundo. Al tocarlo el dragón se suma al contador (3 fragmentos = un tótem que revive).

### GameManager

*class* : MonoBehaviour · `Control/GameManager.cs`

Controla la partida: estado, modo de juego, puntos, monedas, revivir con el Ángel, victoria, Game Over y reinicio. Es un singleton: solo existe uno y se accede con GameManager.Instancia.

| Miembro | Descripción |
|---|---|
| `public static GameManager Instancia` | Única instancia del GameManager en la escena. |
| `public EstadoPartida Estado` | Estado actual de la partida. |
| `public ModoJuego Modo` | Modo de juego en curso (Infinito, Niveles o Biomas). |
| `public int Puntos` | Puntos de la partida (obstáculos superados). |
| `public float MultiplicadorVelocidad` | Velocidad de los obstáculos según el modo y el nivel (1 = normal). |
| `public int Record` | Mejor puntuación guardada del modo Infinito. |
| `public bool NuevoRecord` | True si la partida que acaba de terminar superó el récord. |
| `public event Action OnProgresoCambiado` | Evento: cambiaron los puntos, las monedas o el nivel. |
| `public event Action OnGameOver` | Evento: la partida terminó por derrota. |
| `public event Action OnVictoria` | Evento: el jugador completó el modo finito. |
| `public event Action&lt;PreguntaPOO&gt; OnPreguntaRevivir` | Evento: hay que mostrar una pregunta de POO para revivir. |
| `public event Action OnRevivir` | Evento: el jugador revivió (el dragón debe reaparecer). |
| `public event Action&lt;string&gt; OnMensaje` | Evento: hay un mensaje corto para mostrar en pantalla. |
| `public void NotificarMensaje(string mensaje)` | Muestra un mensaje corto en pantalla. |
| `public void SumarPunto()` | Suma un obstáculo superado, solo si la partida sigue en curso. |
| `public void ComprobarVictoria()` | Si el modo ya terminó (nivel final completado), gana la partida. |
| `public void RecogerObjeto(ObjetoJuego objeto)` | El dragón recogió un objeto (moneda, oveja...): se suma al jugador y al modo. |
| `public int ExplotarOveja(Oveja oveja, Personaje personaje)` | Una oveja explotó (quemada por un dragón o tocada por el Jinete): se suman las monedas al jugador y al modo. Devuelve las monedas ganadas. |
| `public void RecogerMoneda(Moneda moneda)` | El dragón recogió una moneda. |
| `public void RecogerFragmentoAngel()` | El dragón recogió un fragmento de Ángel. |
| `public void TerminarPartida()` | El dragón perdió (choque o salió de pantalla). Con 3 fragmentos del Ángel revive; con 2, responde una pregunta; si no, la partida termina. |
| `public void ResponderPregunta(int indiceElegido)` | La pregunta de POO fue respondida: se elige la opción indicada. |
| `public void Reiniciar()` | Recarga la escena actual para empezar de cero. |

### MonedaRecogible

*class* : MonoBehaviour · `Control/MonedaRecogible.cs`

Moneda que viaja dentro del hueco de las torres. Al tocarla el dragón, el GameManager la suma y la moneda desaparece. Con la Runa de Imán equipada, las monedas cercanas se acercan solas al dragón. Va como hija del prefab ParTorres y necesita un Collider2D con Is Trigger.

### ObstacleSpawner

*class* : MonoBehaviour · `Control/ObstacleSpawner.cs`

Genera las columnas y todo lo que aparece entre ellas: enemigos, fragmentos de Ángel y ovejas. La distancia entre columnas y la frecuencia de los extras las dicta el modo de juego (nivel o bioma).

### ObstaculoMovil

*class* : MonoBehaviour · `Control/ObstaculoMovil.cs`

Mueve un obstáculo hacia la izquierda y lo destruye cuando sale de la pantalla. La velocidad es la base del juego por el factor del modo (nivel, bioma o escalón de dificultad).

### OvejaEnJuego

*class* : MonoBehaviour · `Control/OvejaEnJuego.cs`

Una oveja que avanza con el mundo. Si el jugador lleva un dragón, la quema automáticamente: apunta su llama durante unos segundos y la oveja explota como palomita dando monedas. El Jinete no tiene llama: si toca la oveja, explota al instante como «bomba de monedas» y da la mitad.

| Miembro | Descripción |
|---|---|
| `public void Inicializar(Oveja ovejaDominio)` | Lo llama la fábrica al crear la oveja. |

### PalomitasEfecto

*class* : MonoBehaviour · `Control/PalomitasEfecto.cs`

Efecto visual de la oveja al explotar «a modo de palomita»: varios granos claros salen disparados y caen. Se crea y se destruye solo.

| Miembro | Descripción |
|---|---|
| `public static void Crear(Vector3 posicion)` | Crea la explosión de palomitas en una posición. |

### SessionManager

*class* : MonoBehaviour · `Control/SessionManager.cs`

Lleva la sesión del usuario durante toda la aplicación (singleton que sobrevive entre escenas). Registra la hora de entrada al iniciar sesión y, al cerrar la aplicación, la hora de salida y la permanencia.

| Miembro | Descripción |
|---|---|
| `public static SessionManager Instancia` | Única instancia del SessionManager. |
| `public SesionUsuario Sesion` | Sesión actual (null hasta que el usuario inicia sesión). |
| `public void IniciarSesion(string usuario)` | Abre una sesión nueva con la hora actual como entrada. |
| `public void CerrarSesion()` | Registra la salida y escribe la bitácora. Solo lo hace una vez, aunque se llame desde el botón Salir y al cerrar la aplicación. |

### UiRuntime

*static class* · `Control/UiRuntime.cs`

Herramientas para crear paneles, textos y botones desde código. Se usan para armar la tienda, los equipables y los biomas sin dibujarlos a mano en el editor.

| Miembro | Descripción |
|---|---|
| `public static RectTransform CrearPanel(Transform padre, string nombre, Vector2 tamano, Color color)` | Crea un panel de color en el centro de su padre. |
| `public static TextMeshProUGUI CrearTexto(Transform padre, string nombre, string texto, float tamanoFuente,` | Crea un texto de TextMeshPro. |
| `public static Button CrearBoton(Transform padre, string nombre, string texto, Vector2 posicion, Vector2 tamano, UnityAction accion)` | Crea un botón con texto que ajusta su tamaño de letra. |
| `public static void PonerTextoBoton(Button boton, string texto)` | Cambia el texto de un botón creado con CrearBoton. |

### ZonaPunto

*class* : MonoBehaviour · `Control/ZonaPunto.cs`

Zona invisible en el hueco de las torres. Cuando el dragón la atraviesa, suma un punto (una sola vez por par de torres).

## UI

### BiomasPanelUI

*class* · `UI/BiomasPanelUI.cs`

Panel para elegir el bioma del modo Biomas, armado por código. Muestra los nueve biomas en una cuadrícula: los desbloqueados se eligen y los bloqueados se compran con monedas.

| Miembro | Descripción |
|---|---|
| `public BiomasPanelUI(Transform padre, Action&lt;Bioma&gt; alElegir)` |  |
| `public void Mostrar()` | Abre el panel. |
| `public void Ocultar()` | Cierra el panel. |

### EquipablesPanelUI

*class* · `UI/EquipablesPanelUI.cs`

Panel de objetos equipables, armado por código. Permite equipar o quitar el Ángel de reserva y las tres runas que se compraron.

| Miembro | Descripción |
|---|---|
| `public EquipablesPanelUI(Transform padre, Action alCambiar)` |  |
| `public void Mostrar()` | Abre el panel. |
| `public void Ocultar()` | Cierra el panel. |

### HUD

*class* : MonoBehaviour · `UI/HUD.cs`

Muestra en pantalla el progreso del modo (puntos, nivel o bioma, y monedas), el estado de la habilidad, los fragmentos del Ángel, la Runa de Escudo, mensajes cortos y los finales (Game Over y Victoria). Escucha los eventos del GameManager. Va en el Canvas.

### LoginUI

*class* : MonoBehaviour · `UI/LoginUI.cs`

Pantalla de inicio de sesión: pide usuario y clave, los valida con el Autenticador y, si son correctos, abre el menú principal.

| Miembro | Descripción |
|---|---|
| `public void Entrar()` | Lo llama el botón Entrar. |

### MenuUI

*class* : MonoBehaviour · `UI/MenuUI.cs`

Controla el menú principal: elegir modo, personaje y bioma, abrir la tienda y los equipables, iniciar la partida y salir. La tienda, los equipables y los biomas se arman por código (no hay que dibujarlos).

| Miembro | Descripción |
|---|---|
| `public void ElegirModoInfinito()` | Botón: elige el modo Infinito. |
| `public void ElegirModoNiveles()` | Botón: elige el modo Niveles. |
| `public void ElegirModoBiomas()` | Botón: elige el modo Biomas y abre el panel de biomas. |
| `public void ElegirJinete()` | Botón: elige al Jinete. |
| `public void ElegirAndary()` | Botón: elige al Dragón Andary (si ya se compró). |
| `public void ElegirGorgon()` | Botón: elige al Dragón Gorgón (si ya se compró). |
| `public void AbrirTienda()` | Botón: abre la tienda. |
| `public void AbrirEquipables()` | Botón: abre el panel de equipables. |
| `public void CerrarEquipables()` | Botón: cierra el panel de equipables. |
| `public void Iniciar()` | Botón: inicia la partida con el modo y el personaje elegidos. |
| `public void Salir()` | Cierra la sesión (escribe la bitácora) y sale de la aplicación. |

### PreguntaUI

*class* : MonoBehaviour · `UI/PreguntaUI.cs`

Panel con la pregunta de POO que aparece cuando el jugador tiene 2 fragmentos del Ángel y pierde. Muestra la pregunta y sus opciones y avisa al GameManager cuál se eligió. IMPORTANTE: este script va en el Canvas (no en el panel), porque el panel se oculta y el script debe seguir activo.

### TiendaPanelUI

*class* · `UI/TiendaPanelUI.cs`

Panel de la tienda, armado por código. Muestra el catálogo con su precio y un botón para comprar cada artículo.

| Miembro | Descripción |
|---|---|
| `public TiendaPanelUI(Transform padre, Action alCambiar)` |  |
| `public void Mostrar()` | Abre la tienda. |
| `public void Ocultar()` | Cierra la tienda. |
