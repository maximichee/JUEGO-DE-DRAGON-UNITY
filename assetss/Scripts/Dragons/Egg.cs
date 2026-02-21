using System;

/// <summary>
/// Representa un huevo de dragón.
/// Puede incubarse y eclosionar en un dragón.
/// </summary>
public class Egg
{
    public DragonType TipoPotencial { get; private set; }
    public Rarity RarezaPotencial { get; private set; }

    public DateTime TiempoCreacion { get; private set; }
    public TimeSpan TiempoIncubacion { get; private set; }

    private bool _eclosionado = false;

    /// <summary>
    /// Crea un nuevo huevo con tipo y rareza aleatoria.
    /// </summary>
    public Egg(TimeSpan tiempoIncubacion)
    {
        TipoPotencial = EggConfig.GetRandomType();
        RarezaPotencial = EggConfig.GetRandomRarity();
        TiempoCreacion = DateTime.Now;
        TiempoIncubacion = tiempoIncubacion;
    }

    /// <summary>
    /// Indica si el huevo está listo para eclosionar.
    /// </summary>
    public bool EstaListo()
    {
        return DateTime.Now - TiempoCreacion >= TiempoIncubacion;
    }

    /// <summary>
    /// Eclosiona el huevo y crea el dragón correspondiente.
    /// </summary>
    public Dragon Eclosionar(string nombreDragon)
    {
        if (_eclosionado)
            throw new InvalidOperationException("Este huevo ya fue eclosionado.");

        if (!EstaListo())
            throw new InvalidOperationException("El huevo aún no está listo para eclosionar.");

        _eclosionado = true;

        return new Dragon(nombreDragon, TipoPotencial, RarezaPotencial);
    }
}