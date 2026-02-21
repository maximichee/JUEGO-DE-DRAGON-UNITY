using System;

/// <summary>
/// Representa un estado activo con duración.
/// </summary>
public class StatusEffect
{
    public Estado Tipo { get; private set; }
    public int TurnosRestantes { get; private set; }

    public StatusEffect(Estado tipo, int duracion)
    {
        Tipo = tipo;
        TurnosRestantes = duracion;
    }

    /// <summary>
    /// Reduce la duración en un turno.
    /// </summary>
    public void ReducirTurno()
    {
        TurnosRestantes--;
    }

    public bool HaTerminado()
    {
        return TurnosRestantes <= 0;
    }
}