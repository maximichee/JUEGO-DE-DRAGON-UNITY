using System.Collections.Generic;

/// <summary>
/// Contiene los modificadores de estadísticas según rareza.
/// Centraliza el acceso a los multiplicadores.
/// </summary>
public static class RarityConfig
{
    private static readonly Dictionary<Rarity, double> _statMultiplier =
        new Dictionary<Rarity, double>
        {
            { Rarity.Comun, 1.0 },
            { Rarity.PocoComun, 1.1 },
            { Rarity.Raro, 1.25 },
            { Rarity.Epico, 1.5 },
            { Rarity.Legendario, 1.8 },
            { Rarity.Mitico, 2.2 }
        };

    /// <summary>
    /// Devuelve el multiplicador correspondiente a la rareza.
    /// Si no existe, retorna 1.0 como fallback seguro.
    /// </summary>
    public static double GetMultiplier(Rarity rarity)
    {
        if (_statMultiplier.ContainsKey(rarity))
            return _statMultiplier[rarity];

        return 1.0;
    }
}