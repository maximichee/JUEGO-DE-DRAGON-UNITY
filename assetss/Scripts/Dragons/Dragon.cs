using System;

/// <summary>
/// Representa un dragón jugable dentro del sistema.
/// Contiene estadísticas base, rareza, estados y comportamiento de combate.
/// </summary>
public class Dragon
{
    public string Nombre { get; private set; }
    public DragonType Tipo { get; private set; }
    public Rarity Rareza { get; private set; }

    public int Nivel { get; private set; }

    public int Vida { get; private set; }
    public int VidaMaxima { get; private set; }

    public int Ataque { get; private set; }
    public int Defensa { get; private set; }

    public StatusEffect EstadoActual { get; private set; }

    /// <summary>
    /// Constructor principal del dragón.
    /// Aplica modificadores según rareza.
    /// </summary>
    public Dragon(string nombre, DragonType tipo, Rarity rareza)
    {
        Nombre = nombre;
        Tipo = tipo;
        Rareza = rareza;
        Nivel = 1;

        int vidaBase = 100;
        int ataqueBase = 20;
        int defensaBase = 10;

        double multiplier = RarityConfig.GetMultiplier(rareza);

        VidaMaxima = (int)(vidaBase * multiplier);
        Vida = VidaMaxima;

        Ataque = (int)(ataqueBase * multiplier);
        Defensa = (int)(defensaBase * multiplier);

        EstadoActual = null;
    }

    /// <summary>
    /// Aumenta el nivel del dragón y escala sus estadísticas.
    /// </summary>
    public void SubirNivel()
    {
        Nivel++;

        VidaMaxima += 20;
        Ataque += 5;
        Defensa += 3;

        Vida = VidaMaxima;

        Console.WriteLine($"{Nombre} subió a nivel {Nivel}.");
    }

    /// <summary>
    /// Ejecuta un ataque contra otro dragón aplicando:
    /// - Estados
    /// - Multiplicador elemental
    /// </summary>
    public void Atacar(Dragon enemigo)
    {
        if (enemigo == null)
            throw new ArgumentNullException(nameof(enemigo));

        if (!EstaVivo())
        {
            Console.WriteLine($"{Nombre} no puede atacar porque está derrotado.");
            return;
        }

        // Si tiene estado que bloquea turno
        if (EstadoActual != null)
        {
            if (EstadoActual.Tipo == Estado.Congelado ||
                EstadoActual.Tipo == Estado.Dormido)
            {
                Console.WriteLine($"{Nombre} pierde el turno debido a {EstadoActual.Tipo}.");
                ProcesarEstado();
                return;
            }
        }

        double multiplicador = TypeEffectiveness.GetMultiplier(this.Tipo, enemigo.Tipo);

        int dañoBase = Ataque - enemigo.Defensa;
        if (dañoBase < 0)
            dañoBase = 0;

        int dañoFinal = (int)(dañoBase * multiplicador);

        enemigo.RecibirDaño(dañoFinal);

        Console.WriteLine(
            $"{Nombre} atacó a {enemigo.Nombre} causando {dañoFinal} de daño (x{multiplicador})."
        );

        ProcesarEstado();
    }

    /// <summary>
    /// Aplica daño recibido.
    /// </summary>
    public void RecibirDaño(int cantidad)
    {
        Vida -= cantidad;

        if (Vida < 0)
            Vida = 0;

        if (!EstaVivo())
        {
            Console.WriteLine($"{Nombre} ha sido derrotado.");
        }
    }

    /// <summary>
    /// Aplica un estado con duración.
    /// </summary>
    public void AplicarEstado(Estado nuevoEstado, int duracion)
    {
        if (EstadoActual != null && !EstadoActual.HaTerminado())
        {
            Console.WriteLine($"{Nombre} ya tiene un estado activo.");
            return;
        }

        EstadoActual = new StatusEffect(nuevoEstado, duracion);

        Console.WriteLine($"{Nombre} ahora está {nuevoEstado} por {duracion} turnos.");
    }

    /// <summary>
    /// Procesa efectos por turno y reduce duración.
    /// </summary>
    public void ProcesarEstado()
    {
        if (EstadoActual == null)
            return;

        switch (EstadoActual.Tipo)
        {
            case Estado.Quemado:
                RecibirDaño(5);
                Console.WriteLine($"{Nombre} sufre daño por quemadura.");
                break;

            case Estado.Paralizado:
                Console.WriteLine($"{Nombre} puede fallar su próximo ataque.");
                break;
        }

        EstadoActual.ReducirTurno();

        if (EstadoActual.HaTerminado())
        {
            Console.WriteLine($"{Nombre} ya no está {EstadoActual.Tipo}.");
            EstadoActual = null;
        }
    }

    /// <summary>
    /// Determina si el dragón sigue vivo.
    /// </summary>
    public bool EstaVivo()
    {
        return Vida > 0;
    }

    /// <summary>
    /// Restaura la vida y limpia estados.
    /// </summary>
    public void CurarCompleto()
    {
        Vida = VidaMaxima;
        EstadoActual = null;

        Console.WriteLine($"{Nombre} fue curado completamente.");
    }
}