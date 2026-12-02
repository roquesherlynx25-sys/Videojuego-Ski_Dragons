# 13. Diseño de juego (reglas)

Todos los números de esta página salen del código: `TablaHabilidades`, las propiedades de cada `Bioma`, `Nivel`, `ModoInfinito` y las constantes de precio. Si se ajusta un valor en el código, hay que actualizar esta tabla.

## 13.1 Modos de juego
| Modo | Fin | Qué cambia | Récord |
|---|---|---|---|
| **Infinito** | No tiene | Cada 50 puntos sube un escalón: velocidad ×(1 + 0.05·escalón) hasta ×1.9, columnas más juntas (6.5 → 5.2) y enemigos más frecuentes y rápidos (hasta ×2.4). Aparecen enemigos (Grifo 50 %, Goblin 50 %), ovejas y fragmentos de Ángel | Sí |
| **Niveles** | Victoria al completar Galaxia | Siete capas de la atmósfera; cada una exige más torres y va más rápida; el cielo cambia de color y el HUD muestra nombre y % de la etapa | No |
| **Biomas** | No tiene | El bioma elegido fija la dificultad, los enemigos, la recarga de las habilidades y lo que da una oveja | No |

### Niveles
| N.º | Nivel | Torres para completarlo | Velocidad |
|---|---|---|---|
| 1 | Tierra | 10 | ×1.0 |
| 2 | Troposfera | 12 | ×1.1 |
| 3 | Estratosfera | 14 | ×1.2 |
| 4 | Mesosfera | 16 | ×1.3 |
| 5 | Termosfera | 18 | ×1.4 |
| 6 | Exosfera | 20 | ×1.5 |
| 7 | Galaxia | 25 | ×1.6 |

### Biomas
| Bioma | Precio | Vel. columnas | Vel. enemigos | Separación | Enemigo cada (columnas) | Grifo / Goblin | Factor de recarga | Oveja (monedas) |
|---|---|---|---|---|---|---|---|---|
| Sabana | incluido | ×1.00 | ×1.10 | 6.5 | 6–8 | 100 % / 0 % | ×1.00 | 5 |
| Montañas | 25 | ×1.20 | ×1.44 | 6.0 | 4–6 | 50 % / 50 % | ×1.10 | 10 |
| Grutas | 50 | ×1.40 | ×1.80 | 5.5 | 3–4 | 40 % / 60 % | ×1.20 | 18 |
| Volcanes (hereda de Montañas) | 100 | ×1.50 | ×1.90 | 5.4 | 3–4 | 40 % / 60 % | ×1.25 | 25 |
| Selva | 250 | ×1.55 | ×2.00 | 5.3 | 2–3 | 40 % / 60 % | ×1.30 | 30 |
| Desierto | 500 | ×1.60 | ×2.10 | 5.2 | 2–3 | 35 % / 65 % | ×1.35 | 35 |
| Tundra | 1 250 | ×1.65 | ×2.20 | 5.2 | 2–3 | 35 % / 65 % | ×1.40 | 40 |
| Taiga | 2 500 | ×1.70 | ×2.30 | 5.2 | 2–3 | 30 % / 70 % | ×1.45 | 45 |
| Marino | 5 000 | ×1.75 | ×2.40 | 5.2 | 2–3 | 30 % / 70 % | ×1.50 | 50 |

Cada bioma posterior es más rápido, más lleno de enemigos, más caro y más generoso con las ovejas: el riesgo se paga con monedas.

## 13.2 Personajes y habilidades
| Personaje | Precio | Habilidad | Vidas | Tecla |
|---|---|---|---|---|
| Jinete | incluido | ninguna (lleva el nombre del usuario) | 1 | — |
| Dragón Andary | 35 | **Tiempo**: el tiempo corre a ×0.5 | 1 | E |
| Dragón Gorgón | 80 | **Dureza**: escudo temporal; además resiste golpes de columna según el nivel | 1 + golpes resistidos | E |

### Tabla de niveles de habilidad
| Nivel | Recarga (s) | Duración Tiempo (s) | Duración escudo (s) | Golpes que resiste el Gorgón | Protección tras el golpe (s) | Precio de la mejora |
|---|---|---|---|---|---|---|
| 1 | 1.50 | 2.5 | 3.0 | 1 | 0.5 | — |
| 2 | 1.35 | 3.0 | 3.5 | 1 | 1.0 | 25 |
| 3 | 1.20 | 3.5 | 4.5 | 2 | 0.5 | 60 |
| 4 | 1.05 | 4.0 | 5.5 | 2 | 1.5 | 130 |
| 5 | 0.85 | 5.0 | 7.0 | 3 | 0.5 | 250 |

**Recarga real** = `máx(1 s, recarga del nivel × factor del bioma)`. Por eso el nivel 5 queda en 1 s en Sabana y en 1.28 s en Marino. La recarga empieza cuando termina el efecto.

## 13.3 Objetos
| Objeto | Cómo se consigue | Efecto |
|---|---|---|
| Moneda | En el hueco de cada par de torres | Suma su valor (×2 con la Runa x2) |
| **Ángel** | Tienda (20, un fragmento) y fragmentos que aparecen cada 8–11 columnas | 3 fragmentos = tótem que revive; con 2 y una respuesta correcta de POO también. Un Ángel de reserva equipado da 1 fragmento al empezar |
| **Oveja** | Aparece sola en Infinito y Biomas | Dragón: la quema (~2 s) y explota como palomita; Jinete: la toca y es bomba de monedas (mitad) |
| **Runa de Escudo** | Tienda (45) | Escudo temporal con la tecla Q; sube de nivel como Dureza |
| **Runa de Imán / Codicia** | Tienda (70) | Atrae las monedas cercanas (radio 4) y el Grifo roba la mitad |
| **Runa x2** | Tienda (60) | Cada moneda vale el doble |

## 13.4 Enemigos
| Enemigo | Comportamiento | Efecto al tocar |
|---|---|---|
| **Grifo Kivalair** | Vuela recto hacia el dragón | Roba 15 monedas (8 con la Runa de Codicia); solo pierde lo que tiene |
| **Goblin** | Corre por abajo y salta en diagonal hacia la altura media cuando el dragón se acerca | Daño al dragón (cuenta como golpe) |

## 13.5 Tienda
| Artículo | Precio | Condición |
|---|---|---|
| Dragón Andary | 35 | — |
| Dragón Gorgón | 80 | — |
| Mejorar Tiempo | 25 / 60 / 130 / 250 | Tener Andary; nivel máximo 5 |
| Mejorar Dureza | 25 / 60 / 130 / 250 | Tener Gorgón; nivel máximo 5 |
| Runa de Escudo | 45 | — |
| Mejorar Runa de Escudo | 25 / 60 / 130 / 250 | Tener la runa |
| Runa de Imán / Codicia | 70 | — |
| Runa x2 | 60 | — |
| Ángel (fragmento de reserva) | 20 | hasta el máximo de reserva |
| Desbloquear biomas | ver 13.1 | — |

## 13.6 Reglas de la partida
- Se pierde al chocar con una columna o un enemigo (sin protección) o al salir de la pantalla.
- Al revivir, el dragón reaparece al centro con 2 s de protección.
- Al terminar: **R** reinicia y **M** vuelve al menú.
- Las monedas, el inventario y el récord de Infinito se guardan entre partidas.
