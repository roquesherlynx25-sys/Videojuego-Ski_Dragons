// Pruebas automáticas de la lógica de DOMINIO (clases C# puras, sin Unity).
// Se compilan junto con Assets/Scripts/Dominio/**/*.cs (ver LEEME.md).
using System;

public static class PruebasDominio
{
    private static int total;
    private static int fallas;

    private static void Ok(bool condicion, string nombre)
    {
        total++;
        if (!condicion) fallas++;
        Console.WriteLine((condicion ? "OK     " : "FALLA  ") + nombre);
    }

    public static int Main()
    {
        Tienda tienda = Tienda.Instancia;

        // ---- Habilidades y tabla (RF-11, RF-12, RF-13) ----
        DragonAndary andary = new DragonAndary();
        Ok(andary.Habilidad.Nivel == 1, "Andary empieza en nivel 1");
        Ok(Math.Abs(TablaHabilidades.Recarga(1) - 1.5f) < 0.001f, "Recarga nivel 1 = 1.5 s");
        Ok(Math.Abs(TablaHabilidades.Recarga(5) - 0.85f) < 0.001f, "Recarga nivel 5 = 0.85 s (la habilidad aplica mínimo 1 s)");
        Ok(andary.Habilidad.Activar() && andary.Habilidad.EstaActiva, "Activar() deja la habilidad activa");
        Ok(!andary.Habilidad.Activar(), "No se puede activar dos veces seguidas");
        andary.Habilidad.MultiplicadorRecarga = 1.5f;
        Ok(andary.Habilidad.RecargaTotal >= 1f, "RecargaTotal nunca baja de 1 s");

        // ---- Personajes ----
        Jinete jinete = new Jinete("jinete");
        Ok(!jinete.TieneHabilidad, "El Jinete no tiene habilidad");
        jinete.RecibirGolpe();
        Ok(!jinete.EstaVivo, "El Jinete muere con un golpe");

        // ---- Tienda y precios (RF-14) ----
        EstadoJugador j = new EstadoJugador();
        Ok(tienda.Catalogo[0].Comprar(j) == ResultadoCompra.MonedasInsuficientes, "Sin monedas no compra");
        j.AgregarMonedas(1000);
        Ok(Tienda.PrecioAndary == 35 && Tienda.PrecioGorgon == 80 && ArticuloAngel.PrecioAngel == 20, "Precios: Andary 35, Gorgón 80, Ángel 20");
        Ok(tienda.Catalogo[0].Comprar(j) == ResultadoCompra.Exito && j.Inventario.TienePersonaje(Inventario.NombreAndary), "Comprar Andary");
        Ok(j.Monedas == 1000 - Tienda.PrecioAndary, "La compra descuenta monedas");
        Ok(tienda.Catalogo[0].Comprar(j) != ResultadoCompra.Exito, "No se compra dos veces el mismo personaje");

        // ---- Mejoras de habilidad (precios 25, 60, 130, 250) ----
        int[] precios = { 25, 60, 130, 250 };
        bool preciosOk = true;
        for (int nivel = 2; nivel <= 5; nivel++)
            preciosOk &= TablaHabilidades.PrecioDeNivel(nivel) == precios[nivel - 2];
        Ok(preciosOk, "Precio de mejora por nivel: 25, 60, 130, 250");

        // ---- Biomas (RF-08, RF-09, RF-14) ----
        Ok(CatalogoBiomas.Todos.Count == 9, "Hay 9 biomas");
        Ok(new Sabana().PrecioDesbloqueo == 0 && new Montanas().PrecioDesbloqueo == 25 && new Grutas().PrecioDesbloqueo == 50, "Precios: Sabana 0, Montañas 25, Grutas 50");
        Ok(new Marino().PrecioDesbloqueo == 5000, "Marino cuesta 5000");
        Ok(new Volcanes() is Montanas, "Volcanes hereda de Montañas");
        EstadoJugador pobre = new EstadoJugador();
        ArticuloBioma grutas = new ArticuloBioma(new Grutas());
        Ok(grutas.Comprar(pobre) == ResultadoCompra.MonedasInsuficientes && !pobre.Inventario.TieneBioma(TipoBioma.Grutas), "Sin monedas no desbloquea");
        pobre.AgregarMonedas(60);
        Ok(grutas.Comprar(pobre) == ResultadoCompra.Exito && pobre.Monedas == 10 && pobre.Inventario.TieneBioma(TipoBioma.Grutas), "Con monedas desbloquea y descuenta");
        Ok(new ModoBiomas(new Grutas()).HayEnemigos, "ModoBiomas tiene enemigos");

        // ---- Niveles (RF-06, RF-07) ----
        ModoNiveles niveles = new ModoNiveles();
        string[] esperados = { "Tierra", "Troposfera", "Estratosfera", "Mesosfera", "Termosfera", "Exosfera", "Galaxia" };
        bool secuenciaOk = true;
        for (int i = 0; i < esperados.Length; i++)
        {
            secuenciaOk &= niveles.NivelActual.Nombre == esperados[i];
            int torres = niveles.NivelActual.ObstaculosParaCompletar;
            for (int k = 0; k < torres; k++) niveles.RegistrarObstaculo();
        }
        Ok(secuenciaOk && niveles.HaTerminado, "Los 7 niveles se completan en orden y el modo termina");

        // ---- Ángel (RF-15) ----
        EstadoJugador ang = new EstadoJugador();
        Angel angel = new Angel();
        ang.AgregarFragmentoAngel(); ang.AgregarFragmentoAngel();
        Ok(!angel.PuedeRevivir(ang) && angel.PuedeRevivirConPregunta(ang), "Con 2 fragmentos: pregunta, no revive directo");
        ang.AgregarFragmentoAngel();
        Ok(angel.PuedeRevivir(ang) && angel.Consumir(ang) && ang.FragmentosAngel == 0, "Con 3 fragmentos revive y se gastan");

        // ---- Oveja (RF-16) ----
        Oveja oveja = new Oveja(10);
        Ok(Oveja.PuedeQuemarla(new DragonGorgon()) && !Oveja.PuedeQuemarla(jinete), "Solo los dragones queman la oveja");
        EstadoJugador o1 = new EstadoJugador();
        Ok(oveja.Explotar(o1, new DragonAndary()) == 10 && o1.Monedas == 10, "Oveja con dragón: recompensa completa");
        EstadoJugador o2 = new EstadoJugador();
        Ok(oveja.Explotar(o2, new Jinete("x")) == 5, "Oveja con Jinete (bomba de monedas): la mitad");
        Ok(new Oveja(1).RecompensaPara(new Jinete("x")) == 1, "Bomba de monedas: mínimo 1");

        // ---- Runas (RF-17) ----
        EstadoJugador r = new EstadoJugador();
        r.Equipar(new RunaDuplicarMonedas());
        r.AgregarMonedas(3);
        Ok(r.Monedas == 6, "Runa x2: cada moneda vale el doble");
        r.Desequipar(r.ObtenerEquipado<RunaDuplicarMonedas>());
        r.AgregarMonedas(3);
        Ok(r.Monedas == 9, "Sin la runa vuelve a valer lo normal");
        Ok(RunaDuplicarMonedas.PrecioBase == 60 && RunaEscudo.PrecioBase == 45 && RunaImanCodicia.PrecioBase == 70, "Precios de runas: 45, 70 y 60");

        // ---- Enemigos (RF-18) ----
        EstadoJugador g = new EstadoJugador();
        g.AgregarMonedas(100);
        Grifo grifo = new Grifo();
        grifo.AlTocar(g);
        Ok(g.Monedas == 85 && grifo.UltimoRobo == 15, "El Grifo roba 15 monedas");
        EstadoJugador pocas = new EstadoJugador();
        pocas.AgregarMonedas(4);
        grifo.AlTocar(pocas);
        Ok(pocas.Monedas == 0 && grifo.UltimoRobo == 4, "El Grifo solo roba lo que hay");
        g.Inventario.AgregarRuna(Inventario.NombreRunaImanCodicia);
        g.Inventario.CambiarEquipada(Inventario.NombreRunaImanCodicia, true);
        g.PrepararPartida(); // vuelve a equipar las runas marcadas en el inventario
        grifo.AlTocar(g);
        Ok(grifo.UltimoRobo == 8, "Con la Runa de Codicia roba la mitad (8)");

        // ---- Inventario y guardado (RF-14, P-20) ----
        EstadoJugador s = new EstadoJugador();
        s.Inventario.AgregarPersonaje(Inventario.NombreGorgon);
        s.Inventario.DesbloquearBioma(TipoBioma.Selva);
        s.Inventario.AgregarRuna(Inventario.NombreRunaDuplicar);
        s.Inventario.CambiarEquipada(Inventario.NombreRunaDuplicar, true);
        Inventario copia = Inventario.Deserializar(s.Inventario.Serializar());
        Ok(copia.TienePersonaje(Inventario.NombreGorgon) && copia.TieneBioma(TipoBioma.Selva)
           && copia.TieneRuna(Inventario.NombreRunaDuplicar) && copia.EstaEquipada(Inventario.NombreRunaDuplicar),
           "El inventario sobrevive a Serializar/Deserializar (guardar y cargar)");

        // ---- Sesión y login (RF-01, RF-02) ----
        Autenticador aut = new Autenticador();
        Ok(aut.Validar("jinete", "dragon2026") == ResultadoLogin.Correcto, "Login correcto");
        Ok(aut.Validar("jinete", "mala") == ResultadoLogin.Incorrecto, "Clave incorrecta");
        Ok(aut.Validar("", "") == ResultadoLogin.CamposVacios, "Campos vacíos");
        SesionUsuario ses = new SesionUsuario("jinete", new DateTime(2026, 11, 28, 10, 0, 0));
        ses.RegistrarSalida(new DateTime(2026, 11, 28, 10, 25, 30));
        Ok(ses.Permanencia == TimeSpan.FromSeconds(25 * 60 + 30), "Permanencia = salida − entrada");

        Console.WriteLine();
        Console.WriteLine("Resultado: " + (total - fallas) + " de " + total + " pruebas correctas.");
        return fallas == 0 ? 0 : 1;
    }
}
