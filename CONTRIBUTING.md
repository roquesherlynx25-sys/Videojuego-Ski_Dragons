# Guía de trabajo del equipo

## Ramas
- `main`: versión estable y entregable. **No se trabaja directo en ella.**
- `develop`: integración. Todo entra por Pull Request.
- `feature/<tema>`: una por tarea (por ejemplo `feature/modo-niveles`).
- `docs/<tema>`: documentación.

## Flujo
1. `git checkout develop && git pull`
2. `git checkout -b feature/<tema>`
3. Trabajar y hacer commits pequeños.
4. Abrir un Pull Request **hacia `develop`** (comprobar «base: develop») y pedir revisión a otro integrante.
5. Al final, un PR de `develop` a `main`.

## Mensajes de commit
`tipo: descripción corta (T##)`, con tipo `feat`, `fix`, `docs`, `chore` o `refactor`. Ejemplo: `feat: agrega modo Niveles (T30)`.

## Reglas de código
- La lógica del juego va en **clases C# puras** en `Assets/Scripts/Dominio/` (sin `MonoBehaviour`).
- Cada tipo y cada miembro público lleva comentario `/// <summary>`.
- Los valores de balance viven en `TablaHabilidades` o en las propiedades de cada `Bioma`, no repartidos por el código.
- Una escena por persona y usar prefabs para evitar conflictos de Git en escenas.
- Antes de commitear: la Console de Unity debe quedar **sin errores rojos**.
- Al agregar clases, regenerar o actualizar `docs/CATALOGO_CLASES.md` y anotar el cambio en `CHANGELOG.md`.

## Definition of Done (una tarea está terminada cuando)
1. Compila sin errores y se probó en Unity.
2. Tiene comentarios `///` y sigue las convenciones.
3. Se documentó (docs afectados y CHANGELOG).
4. Pasó revisión por Pull Request.
