using System.Collections.Generic;

/// <summary>
/// Maneja la lógica de multiplicadores entre tipos.
/// </summary>
public static class TypeEffectiveness
{
    private static Dictionary<DragonType, Dictionary<DragonType, double>> _matrix;

    /// <summary>
    /// Inicializa la matriz desde archivo externo.
    /// Debe ejecutarse una sola vez al iniciar el juego.
    /// </summary>
    public static void Initialize(string filePath)
    {
        _matrix = TypeEffectivenessLoader.Load(filePath);
    }

    /// <summary>
    /// Devuelve el multiplicador entre atacante y defensor.
    /// Si no existe combinación definida, retorna 1.0.
    /// </summary>
    public static double GetMultiplier(DragonType attacker, DragonType defender)
    {
        if (_matrix.ContainsKey(attacker) &&
            _matrix[attacker].ContainsKey(defender))
        {
            return _matrix[attacker][defender];
        }

        return 1.0;
    }
}