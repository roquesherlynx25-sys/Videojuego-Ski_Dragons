# 6. Secuencias, estados y flujo de escenas

## 6.1 Flujo de escenas
![Flujo de escenas](assets/diagrama-6-flujo-escenas.png)

| Escena | Contenido | Siguiente |
|---|---|---|
| `Login` | LoginUI, Autenticador, SessionManager (no se destruye al cambiar de escena) | MenuPrincipal |
| `MenuPrincipal` | MenuUI y sus paneles (tienda, equipables, biomas) | Juego |
| `Juego` | GameManager, dragón, ObstacleSpawner, HUD, PreguntaUI | MenuPrincipal (tecla M al terminar) |

## 6.2 Estados de la partida
![Estados de la partida](assets/diagrama-5-estados-partida.png)

`EstadoPartida` tiene cuatro valores: `Jugando`, `Pregunta`, `GameOver` y `Victoria`. Mientras está en `Pregunta`, `GameOver` o `Victoria` el tiempo del juego se detiene.

## 6.3 Secuencia de inicio de sesión
![Diagrama de secuencia del login](assets/diagrama-10-secuencia-login.png)

![Flujo de login](assets/diagrama-7-flujo-login.png)

| Paso | Quién | Acción |
|---|---|---|
| 1 | Jugador | Escribe usuario y clave y pulsa Entrar |
| 2 | LoginUI | Llama a `Autenticador.Validar(usuario, clave)` |
| 3 | Autenticador | Devuelve `Correcto`, `CamposVacios` o `Incorrecto` |
| 4 | LoginUI | Si no es correcto, muestra el error; si lo es, sigue |
| 5 | SessionManager | `IniciarSesion(usuario)`: crea la `SesionUsuario` con la hora de entrada |
| 6 | LoginUI | Carga la escena `MenuPrincipal` |
| 7 | MenuUI (al salir) | `SessionManager.CerrarSesion()`: registra la salida y `Bitacora.Registrar()` escribe la línea |

## 6.4 Secuencia de revivir con el Ángel
![Diagrama de secuencia de revivir](assets/diagrama-11-secuencia-revivir.png)

![Flujo de revivir](assets/diagrama-9-flujo-revivir.png)

| Paso | Quién | Acción |
|---|---|---|
| 1 | DragonController | Detecta un choque y llama a `GameManager.TerminarPartida()` (si el dragón es el Gorgón, antes gasta sus golpes resistidos) |
| 2 | GameManager | Si hay 3 fragmentos: `Angel.Consumir()` y `Revivir()` |
| 3 | GameManager | Si hay 2: dispara `OnPreguntaRevivir(pregunta)` y pasa a `Pregunta` |
| 4 | PreguntaUI | Muestra la pregunta; el jugador elige y llama `ResponderPregunta(indice)` |
| 5 | GameManager | Si es correcta: suma el fragmento que faltaba y revive; si no, `GameOver` |
| 6 | DragonController | Al recibir `OnRevivir`, reaparece al centro con 2 s de protección |

## 6.5 Secuencia de la oveja
![Flujo de la oveja](assets/diagrama-8-flujo-oveja.png)

![Diagrama de secuencia de la oveja](assets/diagrama-13-secuencia-oveja.png)

## 6.6 Secuencia de una compra en la tienda
![Diagrama de secuencia de la compra](assets/diagrama-12-secuencia-compra.png)

