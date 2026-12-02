# 1. Definición del problema

## Descripción general
**Sky Dragons** es un videojuego 2D tipo *Flappy Bird*: el jugador controla a un jinete o a un dragón que avanza solo hacia la derecha; con cada aleteo sube y, si no aletea, cae por gravedad. Debe pasar por el hueco entre pares de torres de un ambiente medieval sin chocar. Cada torre superada suma un punto y en cada hueco hay monedas que sirven para comprar cosas en la tienda.

## Problema que se resuelve
La materia pide **aplicar la Programación Orientada a Objetos** en un proyecto completo. El problema es diseñar un videojuego cuyas reglas se modelen con clases, herencia, polimorfismo, interfaces, composición, eventos y manejo de excepciones, y que además cumpla con:

- acceso con usuario y clave (los mismos para todos);
- registro de la hora de entrada, la hora de salida y el tiempo de permanencia;
- un menú inicial con modo de juego, objetos equipables y selector de personaje;
- documentación de todas las etapas de elaboración y un ejecutable que corra sin Unity.

## Idea general del juego
| Elemento | Descripción |
|---|---|
| Mecánica base | Aletear para esquivar columnas; avance automático; Game Over al chocar. |
| Modos | **Infinito** (puntos y monedas, con récord), **Niveles** (siete capas de la atmósfera, de la Tierra a la Galaxia, con victoria) y **Biomas** (nueve escenarios con enemigos, ovejas y dificultad propia). |
| Personajes | **Jinete** (sin habilidad), **Dragón Andary** (habilidad Tiempo ×0.5) y **Dragón Gorgón** (habilidad Dureza: escudo). Todas las habilidades tienen recarga y se pueden mejorar. |
| Objetos | **Ángel** (3 fragmentos = tótem que revive; con 2, pregunta de POO), **Oveja** (el dragón la quema y explota como palomita; con el Jinete es bomba de monedas) y **Runas** (Escudo, Imán/Codicia y x2). |
| Economía | Las monedas se guardan entre partidas y se gastan en personajes, mejoras, runas, Ángeles y en desbloquear biomas. |

## Alcance
- **Incluido (MVP y deseables):** login, bitácora, menú, los tres modos, tres personajes, habilidades con recarga y niveles, tienda, inventario y guardado, Ángel con pregunta, Oveja, tres runas, dos enemigos (Grifo Kivalair y Goblin) y nueve biomas.
- **Fuera de alcance:** misiones, multijugador, sonido y música propios; pasan a `11-trabajo-futuro.md`.

## Restricciones
- Plazo: del 12 de noviembre al 2 de diciembre de 2026 (21 días).
- Cuatro integrantes, una versión fija de Unity (6.3 LTS) y arte libre (CC0 / CC BY).
- El ejecutable debe correr en Windows sin tener Unity instalado.
