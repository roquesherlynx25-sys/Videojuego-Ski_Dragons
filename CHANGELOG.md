# Changelog

Formato: [Keep a Changelog](https://keepachangelog.com/es-ES/1.1.0/). Versionado: `MAYOR.MENOR`.

## [1.0] – 2026-12-02 (entrega)
### Agregado
- **Guía de usuario** (`docs/14-guia-de-usuario.md` y `docs/Guia_de_usuario.pdf`).
- Diagramas de secuencia (login, revivir, compra y oveja), de casos de uso y de arquitectura por capas; bocetos de interfaz en `docs/assets/bocetos/`.
- Guía de entrega y scripts para armar el paquete (`entrega/`).
- Runa x2 (duplicar monedas) con su fila en la tienda y en Equipables.
- Oveja como **bomba de monedas** para el Jinete (da la mitad de la recompensa al tocarla).
- Pruebas automáticas del dominio (`docs/assets/pruebas-dominio/`, 39 de 39 correctas).
- Documentación completa `docs/00` a `docs/14`, README, CONTRIBUTING, catálogo de clases generado del código y diagramas (PNG y Mermaid).
- Escena `Login` en el Build Settings como escena 0.
### Cambiado
- **Economía**: precios y recargas divididos entre 10 (Ángel 20, Andary 35, Gorgón 80, mejoras 25/60/130/250, runas 45/70/60, biomas 25 a 5 000; recarga de habilidades 1.5 s a 0.85 s con mínimo real de 1 s).
- Panel de la tienda con las filas más juntas para que quepa la Runa x2.
- Si el bioma elegido quedó bloqueado, el menú abre el panel de biomas en lugar de iniciar.
- Comentarios `///` en todos los miembros públicos.
### Eliminado
- Escena `Pruebas` y los scripts `PruebaDragones`, `PruebaEstado` y `PruebaPersonaje` (solo servían de sandbox).

## [0.9] – 2026-11-24
### Agregado
- Tienda, inventario y guardado (`Tienda`, `ArticuloTienda` y sus cinco hijas, `Inventario`).
- Nueve biomas (Sabana, Montañas, Volcanes, Grutas, Selva, Desierto, Tundra, Taiga y Marino) y `ModoBiomas`.
- Enemigos Grifo Kivalair y Goblin; Oveja con efecto de palomitas; Runas de Escudo y de Imán/Codicia.
- `TablaHabilidades` (cinco niveles) y mejoras de habilidad.
- `ArteJuego` y `ElementosJuego`: arte opcional desde `Resources/Sprites` y elementos creados por código.

## [0.8] – 2026-11-21
### Agregado
- Modo Niveles con siete capas de la atmósfera y pantalla de Victoria.
- Capturas de las pruebas P-01, P-06, P-07 y P-12.

## [0.7] – 2026-11-18
### Agregado
- Ángel con fragmentos y pregunta de POO; modo Infinito con monedas y récord.

## [0.6] – 2026-11-16
### Agregado
- Menú principal con selección de modo y personaje; personaje y habilidades conectados con la partida.

## [0.5] – 2026-11-15
### Agregado
- `GameManager`, torres aleatorias, `Personaje`, `Jinete`, dragones Andary y Gorgón, habilidades Tiempo y Dureza, `ObjetoJuego`, `IEquipable`, `Moneda` y `EstadoJugador`.

## [0.1] – 2026-11-14
### Agregado
- Proyecto Unity 2D con estructura base, aleteo y gravedad del dragón.
