using System;

/// <summary>
/// Oveja: aparece en los biomas (y en el modo Infinito). Si el jugador
/// lleva un dragón, la quema y tras unos segundos explota como palomita
/// y da monedas. El Jinete no tiene llama: para él la oveja es una «bomba
/// de monedas» que explota al tocarla y da la mitad de monedas.
/// </summary>
public class Oveja : ObjetoJuego
{
    /// <summary>Monedas que da al explotar.</summary>
    public int Recompensa { get; }

    /// <summary>Crea una oveja con la recompensa base (5 monedas).</summary>
    public Oveja() : this(5)
    {
    }

    /// <summary>Crea una oveja con la recompensa del bioma (sobrecarga).</summary>
    public Oveja(int recompensa) : base("Oveja", "Al quemarla explota como palomita y da monedas.", 0, OrigenObjeto.Biomas)
    {
        Recompensa = recompensa < 1 ? 1 : recompensa;
    }

    /// <summary>Solo los dragones queman ovejas; el Jinete no.</summary>
    public static bool PuedeQuemarla(Personaje personaje)
    {
        return personaje is Dragon;
    }

    /// <summary>
    /// Monedas que da según quién la hace explotar: la recompensa completa
    /// con un dragón (quemándola) y la mitad con el Jinete (bomba de monedas).
    /// </summary>
    public int RecompensaPara(Personaje personaje)
    {
        return PuedeQuemarla(personaje) ? Recompensa : Math.Max(1, Recompensa / 2);
    }

    /// <summary>
    /// La oveja explota y suma monedas al jugador (con el multiplicador de
    /// monedas activo). Devuelve cuántas monedas ganó de verdad.
    /// </summary>
    public int Explotar(EstadoJugador jugador, Personaje personaje)
    {
        if (jugador == null) throw new ArgumentNullException(nameof(jugador));

        int antes = jugador.Monedas;
        jugador.AgregarMonedas(RecompensaPara(personaje));
        return jugador.Monedas - antes;
    }

    /// <summary>Al explotar la oveja suma su recompensa al jugador.</summary>
    public override void AlRecoger(EstadoJugador jugador)
    {
        jugador.AgregarMonedas(Recompensa);
    }
}
