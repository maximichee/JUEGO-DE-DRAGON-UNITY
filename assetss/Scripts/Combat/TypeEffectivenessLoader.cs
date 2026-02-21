using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;

/// <summary>
/// Responsable de cargar desde archivo JSON
/// la matriz de efectividad de tipos.
/// </summary>
public static class TypeEffectivenessLoader
{
    public static Dictionary<DragonType, Dictionary<DragonType, double>> Load(string filePath)
    {
        var json = File.ReadAllText(filePath);

        var rawData = JsonSerializer.Deserialize<Dictionary<string, Dictionary<string, double>>>(json);

        var result = new Dictionary<DragonType, Dictionary<DragonType, double>>();

        foreach (var attacker in rawData)
        {
            var attackerType = Enum.Parse<DragonType>(attacker.Key);
            var defenderDict = new Dictionary<DragonType, double>();

            foreach (var defender in attacker.Value)
            {
                var defenderType = Enum.Parse<DragonType>(defender.Key);
                defenderDict[defenderType] = defender.Value;
            }

            result[attackerType] = defenderDict;
        }

        return result;
    }
}