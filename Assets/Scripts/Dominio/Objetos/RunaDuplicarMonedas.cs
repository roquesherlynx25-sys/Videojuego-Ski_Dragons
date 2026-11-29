/// <summary>
/// Runa x2 (duplicar monedas): mientras está equipada, cada moneda que el
/// jugador recoge vale el doble (monedas del hueco, oveja y bomba de monedas).
/// Usa el multiplicador de monedas del EstadoJugador.
/// </summary>
public class RunaDuplicarMonedas : Runa
{
    /// <summary>Precio en la tienda.</summary>
    public const int PrecioBase = 60;

    /// <summary>Multiplicador que aplica mientras está equipada.</summary>
    public const int Multiplicador = 2;

    /// <summary>Crea la runa x2.</summary>
    public RunaDuplicarMonedas() : base("Runa x2", "Duplica las monedas que recoges.", PrecioBase, 1)
    {
    }

    /// <summary>Al equiparla, las monedas valen el doble.</summary>
    public override void AlEquipar(EstadoJugador jugador)
    {
        jugador.MultiplicadorMonedas = Multiplicador;
    }

    /// <summary>Al quitarla, las monedas vuelven a valer lo normal.</summary>
    public override void AlDesequipar(EstadoJugador jugador)
    {
        jugador.MultiplicadorMonedas = 1;
    }
}
