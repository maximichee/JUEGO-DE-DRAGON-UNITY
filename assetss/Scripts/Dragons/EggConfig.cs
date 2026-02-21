using System;
using System.Collections.Generic;
using System.Linq;

/// <summary>
/// Configuración central del sistema de huevos.
/// Define probabilidades de rareza.
/// </summary>
public static class EggConfig
{
    // Probabilidades en porcentaje (deben sumar 100)
    private static readonly Dictionary<Rarity, int> _rarityChances =
        new Dictionary<Rarity, int>
        {
            { Rarity.Comun, 50 },
            { Rarity.PocoComun, 25 },
            { Rarity.Raro, 15 },
            { Rarity.Epico, 7 },
            { Rarity.Legendario, 2 },
            { Rarity.Mitico, 1 }
        };

    private static readonly Random _random = new Random();

    /// <summary>
    /// Devuelve una rareza según probabilidad configurada.
    /// </summary>
    public static Rarity GetRandomRarity()
    {
        int roll = _random.Next(1, 101);
        int acumulado = 0;

        foreach (var entry in _rarityChances)
        {
            acumulado += entry.Value;
            if (roll <= acumulado)
                return entry.Key;
        }

        return Rarity.Comun; // fallback seguro
    }

    /// <summary>
    /// Devuelve un tipo elemental aleatorio.
    /// </summary>
    public static DragonType GetRandomType()
    {
        var values = Enum.GetValues(typeof(DragonType));
        return (DragonType)values.GetValue(_random.Next(values.Length));
    }
}