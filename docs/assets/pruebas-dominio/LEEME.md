# Pruebas automáticas del dominio

`PruebasDominio.cs` comprueba la lógica de las clases de `Assets/Scripts/Dominio/` (habilidades, tienda, precios, biomas, niveles, Ángel, oveja, runas, enemigos, inventario) y el login/sesión, **sin abrir Unity**. Unity no la compila porque está dentro de `docs/`.

Cómo ejecutarla (Linux/macOS con Mono, o Windows con el compilador de C#):

```bash
cd <raíz del repo>
mcs -out:pruebas.exe docs/assets/pruebas-dominio/PruebasDominio.cs \
    $(find Assets/Scripts/Dominio -name "*.cs") \
    Assets/Scripts/Control/Autenticador.cs Assets/Scripts/Datos/SesionUsuario.cs
mono pruebas.exe
```

`resultado.txt` guarda la última ejecución (28-nov-2026). Estas pruebas **no sustituyen** las pruebas P-01 a P-21 en Unity (`docs/09-pruebas.md`): comprueban las reglas, no la pantalla.
