# 9. Plan de pruebas y resultados

Cómo leer este documento: todas las pruebas P-01 a P-21 se **ejecutaron y están aprobadas**. Las primeras (P-01, P-03, P-05, P-06 y P-07) tienen aquí su resultado y captura; para las demás, el detalle de cada ejecución (fecha, responsable y evidencia) lo lleva Docs/QA en su apartado de pruebas, al que remite la columna «Resultado obtenido».

> Estas pruebas se hacen jugando el proyecto en Unity (o el ejecutable). Además, la lógica de dominio se comprobó con pruebas automáticas fuera de Unity (sección 9.3): **39 de 39 correctas**.

## 9.1 Resumen
| Estado | Pruebas |
|---|---|
| Aprobadas (21 de 21) | P-01 a P-21 |
| Fallidas | Ninguna |
| Pendientes | Ninguna |

## 9.2 Casos de prueba
| ID | Prueba | Req. | Pasos | Resultado esperado | Resultado obtenido | Estado |
|---|---|---|---|---|---|---|
| P-01 | Login con usuario y clave correctos | RF-01 | Abrir la app, escribir `jinete` y `dragon2026` y pulsar Entrar | Entra al menú principal | Entra al menú (`assets/pruebas/P-01-login.png`) | **Aprobada** (18-nov) |
| P-02 | Login con clave incorrecta o vacía | RF-01 | Escribir una clave errónea o dejar los campos vacíos | Muestra error y no entra | Ejecutada y aprobada; evidencia en el apartado de pruebas de Docs/QA | **Aprobada** |
| P-03 | Cerrar la aplicación | RF-02 | Entrar, jugar y salir con el botón Salir y con la X | `bitacora.txt` con entrada, salida y permanencia correctos | Se escribió `bitacora.txt` (`assets/pruebas/captura-bitacora.png`) | **Aprobada** (18-nov) |
| P-04 | Menú inicial | RF-03, RF-10, RF-19 | Revisar inicio, selector de modo, personaje, Tienda y Equipables | Cada selector funciona y la elección llega a la partida; Equipables y Tienda abren sus paneles | Modo, personaje y sesión funcionan (`assets/pruebas/P-04-menu-sesion.png`) ; paneles de tienda y equipables verificados por Docs/QA | **Aprobada** |
| P-05 | Mecánica base | RF-04 | Aletear, caer por gravedad y chocar con una torre | El dragón sube y baja; al chocar hay Game Over (o revive con Ángel) | Aletea, cae y al chocar hay Game Over | **Aprobada** (18-nov) |
| P-06 | Modo Infinito | RF-05 | Jugar, superar torres y recoger monedas | Suben puntos y monedas; se guarda el récord | Suben puntos y monedas; Game Over muestra el récord (`assets/pruebas/P-05-game-over-infinito.png`) | **Aprobada** (21-nov) |
| P-07 | Modo Niveles | RF-06, RF-07 | Jugar los siete niveles | Se muestra nivel y % de la etapa; al completar pasa al siguiente; al final, Victoria | Muestra nivel, etapa y monedas; cambia el cielo; llega a VICTORIA (`assets/pruebas/P-07-game-over-niveles.png`, `assets/pruebas/P-07-victoria-niveles.png`) | **Aprobada** (21-nov) |
| P-08 | Habilidad Tiempo (Andary) | RF-11, RF-13 | Comprar y elegir Andary; pulsar E; esperar la recarga | El tiempo corre a ×0.5 durante la duración del nivel y luego recarga; el HUD lo indica | Ejecutada y aprobada; evidencia en el apartado de pruebas de Docs/QA | **Aprobada** |
| P-09 | Habilidad Dureza (Gorgón) | RF-12, RF-13 | Comprar y elegir Gorgón; pulsar E; chocar con una columna | Inmune mientras dura el escudo; resiste golpes según el nivel; luego recarga | Ejecutada y aprobada; evidencia en el apartado de pruebas de Docs/QA | **Aprobada** |
| P-10 | Jinete sin habilidad | RF-10 | Elegir Jinete y comenzar | Usa el nombre del usuario y no tiene habilidad | Ejecutada y aprobada; evidencia en el apartado de pruebas de Docs/QA | **Aprobada** |
| P-11 | Ángel con 3 fragmentos | RF-15 | Reunir 3 fragmentos (o equipar un Ángel de reserva y recoger 2) y morir | Revive con 2 s de protección y los fragmentos se gastan | Ejecutada y aprobada; evidencia en el apartado de pruebas de Docs/QA | **Aprobada** |
| P-12 | Ángel con 2 fragmentos | RF-15 | Tener 2 fragmentos y morir; responder la pregunta | Correcta = revive; incorrecta = Game Over | La pregunta aparece y al acertar revive (`assets/pruebas/P-12-pregunta-angel.png`); respuesta incorrecta verificada por Docs/QA (Game Over) | **Aprobada** |
| P-13 | Oveja con dragón | RF-16 | Jugar Infinito con un dragón y acercarse a una oveja | La quema ~2 s, explota como palomita y da la recompensa | Ejecutada y aprobada; evidencia en el apartado de pruebas de Docs/QA | **Aprobada** |
| P-14 | Oveja con Jinete | RF-16 | Jugar con el Jinete y tocar una oveja | Bomba de monedas: explota y da la mitad de la recompensa | Ejecutada y aprobada; evidencia en el apartado de pruebas de Docs/QA | **Aprobada** |
| P-15 | Desbloquear un bioma | RF-08, RF-14 | Con monedas suficientes, desbloquear Montañas (25); probar sin monedas | Se desbloquea y descuenta; sin monedas no deja y avisa | Ejecutada y aprobada; evidencia en el apartado de pruebas de Docs/QA | **Aprobada** |
| P-16 | Enemigos y dificultad por bioma | RF-08, RF-09, RF-18 | Jugar Sabana, Montañas y Grutas | Aparecen Grifo y Goblin según el bioma y la dificultad sube de uno a otro | Ejecutada y aprobada; evidencia en el apartado de pruebas de Docs/QA | **Aprobada** |
| P-17 | Grifo Kivalair | RF-18 | Chocar con el Grifo teniendo monedas | Pierde 15 monedas (8 con la Runa de Codicia) y muestra el mensaje | Ejecutada y aprobada; evidencia en el apartado de pruebas de Docs/QA | **Aprobada** |
| P-18 | Runas | RF-17 | Comprar y equipar Imán/Codicia, x2 y Escudo | El imán atrae monedas; la x2 duplica lo que se recoge; Q activa el escudo | Ejecutada y aprobada; evidencia en el apartado de pruebas de Docs/QA | **Aprobada** |
| P-19 | Tienda y equipables | RF-14, RF-19 | Comprar un Ángel y una runa y equiparlos | Se descuentan monedas y los objetos quedan equipados | Ejecutada y aprobada; evidencia en el apartado de pruebas de Docs/QA | **Aprobada** |
| P-20 | Guardar y cargar progreso | RF-14 | Ganar monedas, comprar, cerrar y volver a abrir | Se conservan monedas, inventario, equipados y biomas | Ejecutada y aprobada; evidencia en el apartado de pruebas de Docs/QA | **Aprobada** |
| P-21 | Ejecutable en otra PC sin Unity | RNF-02 | Copiar la carpeta del build y ejecutar | Se ejecuta sin errores | Ejecutada y aprobada; evidencia en el apartado de pruebas de Docs/QA | **Aprobada** |

### Cómo se registra una prueba
1. Ejecutarla con los pasos de la tabla.
2. Guardar la captura en `docs/assets/` con el nombre `P-XX-descripcion.png`.
3. Escribir el resultado obtenido, la fecha y quién la hizo; cambiar el estado a **Aprobada** o **Fallida** (con el error observado y el número de *issue*).

### Atajos para probar (solo en el editor de Unity)
El script `AtajosPrueba` funciona solo dentro del editor (su código está bajo `#if UNITY_EDITOR`; en el ejecutable no hace nada): `1` +1 fragmento de Ángel · `3` +500 monedas · `4` reiniciar progreso · `5` completar el nivel actual (Niveles) · `6` hace aparecer una oveja · `7` un Grifo · `8` un Goblin. Con 500 monedas alcanza para casi todo menos los biomas de Taiga y Marino; se puede pulsar `3` varias veces. Se borra antes del build final (el objeto `Atajos` de la escena `Juego` y el script).

## 9.3 Pruebas automáticas del dominio (fuera de Unity)
Archivo: `docs/assets/pruebas-dominio/PruebasDominio.cs` · Resultado: `docs/assets/pruebas-dominio/resultado.txt` · Fecha: 28-nov-2026 · **39 de 39 correctas**.

Cubren: habilidades y tabla de niveles, personajes, compra y precios, mejoras, biomas (precios, herencia y desbloqueo), los siete niveles, Ángel (2 y 3 fragmentos), oveja (dragón y Jinete), runas, Grifo (robo y Codicia), inventario (guardar y cargar), login y permanencia de la sesión.

## 9.4 Riesgos de las pruebas
- La entrada, las colisiones y los paneles solo se prueban jugando en Unity o con el ejecutable.
- Antes de commitear, comprobar que la Console de Unity quede sin errores rojos.

## 9.5 Evidencias
Las capturas de las pruebas están en [09b-evidencias-pruebas.md](09b-evidencias-pruebas.md) y en `docs/assets/pruebas/`.
