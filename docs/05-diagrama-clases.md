# 5. Diagrama de clases

El catálogo completo (86+ tipos, con sus miembros públicos) está en [`CATALOGO_CLASES.md`](CATALOGO_CLASES.md) y se generó a partir de los comentarios `///` del código. Aquí se muestran los diagramas por paquete. Cada uno viene en **Mermaid** (se ve en GitHub) y como **PNG** exportado (`docs/assets/`).

Notación: flecha con triángulo vacío = herencia; línea punteada = implementa una interfaz; rombo = composición; flecha simple = usa / crea.

## 5.1 Personajes y habilidades
```mermaid
classDiagram
    class Personaje { <<abstract>> +Nombre +Vidas +Rol +RecibirGolpe() +UsarHabilidad() }
    class Jinete
    class Dragon { <<abstract>> +Habilidad }
    class DragonAndary { +Tiempo }
    class DragonGorgon { +Dureza }
    class IHabilidad { <<interface>> }
    class Habilidad { <<abstract>> +Nivel +Duracion +RecargaTotal +Activar() }
    class HabilidadTiempo { +EscalaTiempo }
    class HabilidadDureza { +EsInmune }
    class TablaHabilidades { <<static>> }
    Personaje <|-- Jinete
    Personaje <|-- Dragon
    Dragon <|-- DragonAndary
    Dragon <|-- DragonGorgon
    IHabilidad <|.. Habilidad
    Habilidad <|-- HabilidadTiempo
    Habilidad <|-- HabilidadDureza
    Dragon *-- Habilidad
    DragonAndary *-- HabilidadTiempo
    DragonGorgon *-- HabilidadDureza
    Habilidad ..> TablaHabilidades
```
![Personajes y habilidades](assets/diagrama-1-personajes-habilidades.png)

## 5.2 Objetos, tienda e inventario
```mermaid
classDiagram
    class ObjetoJuego { <<abstract>> +Nombre +Precio +Origen +AlRecoger() }
    class IEquipable { <<interface>> +AlEquipar() +AlDesequipar() }
    class Moneda
    class Angel
    class Oveja { +Explotar() +RecompensaPara() }
    class Runa { <<abstract>> }
    class RunaEscudo
    class RunaImanCodicia
    class RunaDuplicarMonedas
    class EstadoJugador { +Monedas +MultiplicadorMonedas +Equipar() }
    class Inventario { +Serializar() +Deserializar() }
    class Tienda { +Catalogo +Comprar() }
    class ArticuloTienda { <<abstract>> +Precio() +Comprar() #Aplicar() }
    ObjetoJuego <|-- Moneda
    ObjetoJuego <|-- Angel
    ObjetoJuego <|-- Oveja
    ObjetoJuego <|-- Runa
    Runa <|-- RunaEscudo
    Runa <|-- RunaImanCodicia
    Runa <|-- RunaDuplicarMonedas
    IEquipable <|.. Angel
    IEquipable <|.. Runa
    ArticuloTienda <|-- ArticuloPersonaje
    ArticuloTienda <|-- ArticuloMejora
    ArticuloTienda <|-- ArticuloRuna
    ArticuloTienda <|-- ArticuloAngel
    ArticuloTienda <|-- ArticuloBioma
    Tienda *-- ArticuloTienda
    EstadoJugador *-- Inventario
    EstadoJugador *-- IEquipable
```
![Objetos, tienda e inventario](assets/diagrama-2-objetos-tienda.png)

## 5.3 Modos y niveles
```mermaid
classDiagram
    class ModoJuego { <<abstract>> +Puntos +MonedasRecogidas +MultiplicadorVelocidad +TextoProgreso() }
    class ModoInfinito
    class ModoNiveles { +NivelActual }
    class ModoBiomas { +Bioma }
    class Nivel { <<abstract>> +ObstaculosParaCompletar +ColorFondo }
    ModoJuego <|-- ModoInfinito
    ModoJuego <|-- ModoNiveles
    ModoJuego <|-- ModoBiomas
    Nivel <|-- Tierra
    Nivel <|-- Troposfera
    Nivel <|-- Estratosfera
    Nivel <|-- Mesosfera
    Nivel <|-- Termosfera
    Nivel <|-- Exosfera
    Nivel <|-- Galaxia
    ModoNiveles *-- Nivel
```
![Modos y niveles](assets/diagrama-3a-modos-niveles.png)

## 5.4 Biomas y enemigos
```mermaid
classDiagram
    class Bioma { <<abstract>> +PrecioDesbloqueo +MultiplicadorVelocidad +FactorRecarga +RecompensaOveja }
    class Enemigo { <<abstract>> +AlTocar() }
    Bioma <|-- Sabana
    Bioma <|-- Montanas
    Montanas <|-- Volcanes
    Bioma <|-- Grutas
    Bioma <|-- Selva
    Bioma <|-- Desierto
    Bioma <|-- Tundra
    Bioma <|-- Taiga
    Bioma <|-- Marino
    Enemigo <|-- Grifo
    Enemigo <|-- Goblin
    ModoBiomas *-- Bioma
```
![Biomas y enemigos](assets/diagrama-3b-biomas-enemigos.png)

## 5.5 Control, presentación y datos
![Control de la partida](assets/diagrama-4a-control-partida.png)

![Presentación, sesión y datos](assets/diagrama-4b-ui-sesion-datos.png)

Los archivos `.dot` de Graphviz que generan los PNG están en `docs/assets/` por si hay que editarlos.
