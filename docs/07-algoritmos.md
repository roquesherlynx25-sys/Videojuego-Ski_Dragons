# 7. Algoritmos (pseudocódigo)

## 7.1 Inicio de sesión
```text
función Validar(usuario, clave):
    si usuario está vacío o clave está vacía: devolver CamposVacios
    si usuario (sin mayúsculas) = "jinete" y clave = "dragon2026": devolver Correcto
    devolver Incorrecto
al pulsar Entrar:
    r = Validar(...)
    si r = Correcto: SessionManager.IniciarSesion(usuario); cargar MenuPrincipal
    si no: mostrar mensaje de error
```

## 7.2 Bitácora de sesión
```text
al cerrar (botón Salir o cerrar la ventana), una sola vez:
    sesion.HoraSalida = ahora
    permanencia = HoraSalida - HoraEntrada
    intentar:
        agregar al archivo bitacora.txt: usuario, entrada, salida, permanencia
    si falla la escritura: guardar UltimoError y seguir (no cierra con error)
```

## 7.3 Aleteo, gravedad y colisión
```text
cada cuadro, si Estado = Jugando:
    si Espacio o clic: velocidadVertical = fuerzaAleteo
    si tecla E: personaje.UsarHabilidad()
    si tecla Q y hay Runa de Escudo equipada: escudo.Activar()
    si el dragón sale de la pantalla (arriba o abajo): GolpeDelMundo()
al chocar con una columna:
    si hay escudo o protección activa: ignorar
    si el personaje tiene vidas extra (Gorgón): restarVida y dar protección breve
    si no: GameManager.TerminarPartida()
```

## 7.4 Generación de obstáculos y extras
```text
cada vez que pasa el tiempo = separacion / (velocidad × multiplicador):
    crear ParTorres con el hueco a altura aleatoria (moneda y zona de punto dentro)
    columnasDesdeEnemigo++ ; columnasDesdeFragmento++
    si columnasDesdeEnemigo >= próximoEnemigo y Modo.HayEnemigos:
        elegir Grifo con probabilidad bioma.ProbabilidadGrifo, si no Goblin
        crear el enemigo a medio camino entre columnas
        próximoEnemigo = aleatorio(MinColumnasEnemigo, MaxColumnasEnemigo)
    si columnasDesdeFragmento >= próximoFragmento: crear fragmento de Ángel (cada 8 a 11 columnas)
    si Modo.HayOvejas y columnasDesdeOveja >= próximaOveja: crear una oveja con la recompensa del bioma
```

## 7.5 Puntos y progreso del modo
```text
al atravesar la ZonaPunto (una vez por par): Modo.RegistrarObstaculo()
    Puntos++
    ModoInfinito: cada 50 puntos sube un escalón (más velocidad, columnas más juntas, enemigos más frecuentes)
    ModoNiveles: si torresDelNivel = ObstaculosParaCompletar: pasar al siguiente nivel; tras Galaxia → Victoria
    notificar OnProgresoCambiado
al recoger una moneda: jugador.AgregarMonedas(valor × MultiplicadorMonedas); Modo.RegistrarMoneda(...)
```

## 7.6 Recarga de habilidades
```text
Activar():
    si EstaLista: duracionRestante = Duracion; EstaActiva = verdadero; OnActivada()
Actualizar(dt):   (con tiempo real, no escalado)
    si EstaActiva: duracionRestante -= dt; si llega a 0: terminar efecto; recargaRestante = RecargaTotal
    si no y recargaRestante > 0: recargaRestante -= dt; si llega a 0: OnLista()
RecargaTotal = max(1 s, TablaHabilidades.Recarga(nivel) × FactorRecarga(bioma))
```

## 7.7 Revivir con el Ángel
```text
TerminarPartida():
    si hay Ángel y fragmentos = 3: gastar 3; Revivir (al centro, 2 s de protección); salir
    si fragmentos = 2: Estado = Pregunta; mostrar pregunta aleatoria; salir
    Estado = GameOver; guardar monedas; si modo Infinito: guardar récord
ResponderPregunta(i):
    si correcta: +1 fragmento; gastar 3; Revivir
    si no: GameOver
```

## 7.8 Oveja explosiva
```text
Oveja avanza con el mundo
si el personaje es Dragón:
    cuando 0 < distancia < alcance (6): empezar a quemar
    mientras quema: tiempo += dt; la oveja se pone roja
    si tiempo >= 2 s: explotar → palomitas y monedas = recompensa del bioma
si el personaje es Jinete:
    al tocar la oveja: explotar → bomba de monedas = recompensa / 2 (mínimo 1)
monedas ganadas = AgregarMonedas(...) (respeta la Runa x2)
```

## 7.9 Tienda y desbloqueo de biomas
```text
ArticuloTienda.Comprar(jugador):       (método plantilla)
    si YaAdquirido: devolver YaAdquirido / NivelMaximo
    si no Disponible: devolver NoDisponible
    si no jugador.GastarMonedas(Precio): devolver MonedasInsuficientes
    Aplicar(jugador)                    (cada artículo define su efecto)
    devolver Exito
Aplicar (ArticuloBioma): inventario.DesbloquearBioma(tipo)
Aplicar (ArticuloMejora): inventario.SubirNivelHabilidad(clave)   (precio = TablaHabilidades.PrecioDeNivel(nivel + 1))
```

## 7.10 Robo del Grifo
```text
Grifo.AlTocar(jugador):
    robo = RoboBase (15) × jugador.FactorRobo      (0.5 con la Runa de Codicia)
    perdidas = jugador.PerderMonedas(robo)         (solo pierde lo que tiene)
    devolver RoboMonedas
```

## 7.11 Guardado y carga
```text
Guardar: PlayerPrefs ← monedas; PlayerPrefs ← Inventario.Serializar() (texto "p=...;b=...;n=...;a=...;r=...;e=...")
Cargar:  jugador.Cargar(monedas); jugador.CargarInventario(Inventario.Deserializar(texto))
Se guarda al terminar la partida, al comprar o equipar y al cerrar la aplicación.
```
