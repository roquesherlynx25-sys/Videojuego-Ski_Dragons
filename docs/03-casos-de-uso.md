# 3. Casos de uso

**Actor:** Jugador (el único actor; no hay administrador).

| ID | Caso de uso | Precondición | Flujo principal | Resultado | RF |
|---|---|---|---|---|---|
| CU-01 | Iniciar sesión | App abierta en la escena Login | Escribe usuario y clave y pulsa Entrar (o Enter) | Se abre la sesión con la hora de entrada y se carga el menú | RF-01, RF-02 |
| CU-02 | Cerrar la aplicación | Sesión abierta | Pulsa Salir o cierra la ventana | Se escribe la bitácora con entrada, salida y permanencia | RF-02 |
| CU-03 | Elegir modo de juego | En el menú | Pulsa Infinito, Niveles o Biomas | El modo queda elegido (Biomas pide un bioma desbloqueado) | RF-03 |
| CU-04 | Elegir personaje | En el menú | Pulsa Jinete, Andary o Gorgón | El personaje queda elegido; si no lo tiene, el menú avisa el precio | RF-10 |
| CU-05 | Jugar una partida | Modo y personaje elegidos | Aletea, esquiva columnas, recoge monedas y evita enemigos | Suma puntos y monedas; termina en Game Over o Victoria | RF-04 a RF-06, RF-18 |
| CU-06 | Usar la habilidad | Dragón con habilidad lista | Pulsa E (Tiempo o Dureza) | El efecto dura unos segundos y luego recarga | RF-11 a RF-13 |
| CU-07 | Usar la Runa de Escudo | Runa equipada | Pulsa Q | Escudo temporal con recarga | RF-17 |
| CU-08 | Revivir con el Ángel | 3 fragmentos (o 2 y pregunta correcta) | Choca; el juego consume el tótem o muestra la pregunta | Reaparece al centro con 2 s de protección | RF-15 |
| CU-09 | Quemar una oveja | Dragón; aparece una oveja | Se acerca; el dragón apunta su llama unos segundos | Explota como palomita y da monedas | RF-16 |
| CU-10 | Hacer explotar una oveja con el Jinete | Jinete; aparece una oveja | La toca | Bomba de monedas (mitad de la recompensa) | RF-16 |
| CU-11 | Comprar en la tienda | Monedas suficientes | Abre Tienda y pulsa Comprar | Se descuentan monedas y se actualiza el inventario | RF-14 |
| CU-12 | Mejorar una habilidad | Tiene el personaje o la runa | Pulsa Mejorar en la tienda | Sube un nivel (hasta 5): menos recarga y más duración | RF-12, RF-13 |
| CU-13 | Equipar objetos | Tiene el Ángel o una runa | Abre Equipables y alterna | El objeto queda equipado para la próxima partida | RF-19 |
| CU-14 | Desbloquear un bioma | Monedas suficientes | Abre Biomas y pulsa Desbloquear | El bioma queda disponible | RF-08, RF-14 |
| CU-15 | Reiniciar o volver al menú | Partida terminada | R reinicia; M vuelve al menú | Nueva partida o menú | RF-04 |

![Diagrama de casos de uso](assets/diagrama-14-casos-de-uso.png)

Versión de texto del mismo diagrama:

```text
                 ┌──────────────────────────────────────────┐
                 │                Sky Dragons               │
                 │  (CU-01) Iniciar sesión                  │
   ┌────────┐    │  (CU-03) Elegir modo   (CU-04) Personaje │
   │Jugador │────│  (CU-05) Jugar ──► (CU-06/07) Habilidad  │
   └────────┘    │            ├────► (CU-08) Revivir        │
                 │            └────► (CU-09/10) Oveja       │
                 │  (CU-11) Tienda ─► (CU-12) Mejorar       │
                 │  (CU-13) Equipables (CU-14) Biomas       │
                 │  (CU-02) Cerrar aplicación               │
                 └──────────────────────────────────────────┘
```
