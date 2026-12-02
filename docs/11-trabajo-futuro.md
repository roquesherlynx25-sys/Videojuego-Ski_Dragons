# 11. Mantenimiento y trabajo futuro

## 11.1 Lo que queda fuera de esta versión
| Idea | Motivo | Esfuerzo estimado |
|---|---|---|
| **Misiones** (decisión del equipo: fuera de alcance) | No estaban en el plan actualizado | Alto |
| **Sonido y música** (efectos de aleteo, explosión de la oveja, tema por bioma) | No hay audio en los recursos y el tiempo se usó en el modo Biomas y la tienda | Medio |
| **Arte propio y animaciones** (Animator para el dragón y la oveja) | Mientras no hay PNG en `Resources/Sprites`, se usan figuras de color; la explosión de la oveja se anima por código | Medio |
| **Fondos con parallax** por bioma (capas de montañas, nubes, cuevas) | Cada bioma solo cambia el color del cielo | Medio |
| **Más enemigos** (uno propio por bioma, con comportamientos nuevos) | Hoy hay dos: Grifo y Goblin, repartidos por probabilidad | Bajo (heredar de `Enemigo`) |
| **Más runas** | Hoy hay tres (Escudo, Imán/Codicia y x2) | Bajo (heredar de `Runa`) |
| **Tabla de récords por usuario** y récord en Niveles y Biomas | El récord solo se guarda en Infinito | Bajo |
| **Pantalla de créditos dentro del juego** | Los créditos están en README y en `12-anexos-creditos.md` | Bajo |
| **Opciones** (volumen, controles, pantalla completa) | No eran requisito | Bajo |
| **Guardado en JSON** en lugar de `PlayerPrefs` | `PlayerPrefs` basta para el proyecto | Bajo |
| **Compra de más niveles de habilidad para la Runa x2 e Imán** | Hoy solo mejoran Tiempo, Dureza y Escudo | Bajo |

## 11.2 Mantenimiento
- Los valores de balance están en `TablaHabilidades` y en las propiedades de cada `Bioma`; ajustar ahí no obliga a tocar otras clases.
- Para agregar un bioma: nueva clase que hereda de `Bioma` (o de un bioma existente), un valor en `TipoBioma` y una línea en `CatalogoBiomas`.
- Para agregar un artículo: nueva clase que hereda de `ArticuloTienda` y una línea en `Tienda`.
- Para agregar arte: soltar el PNG en `Assets/Resources/Sprites/` con el nombre que busca `ArteJuego` (ver `12-anexos-creditos.md`).
- Antes de cada versión: actualizar `CHANGELOG.md` y `CATALOGO_CLASES.md`.
