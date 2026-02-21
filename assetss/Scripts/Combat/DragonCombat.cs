using System;

public static class SistemaTipos
{
    // Matriz de ventaja: [Atacante][Defensor] => multiplicador
    public static double ObtenerMultiplicador(DragonType atacante, DragonType defensor)
    {
        switch(atacante)
        {
            case DragonType.Fuego:
                if(defensor == DragonType.Hielo) return 2.0;  // Fuego es fuerte contra Hielo
                if(defensor == DragonType.Aire) return 0.8;   // Fuego es débil contra Aire
                break;

            case DragonType.Hielo:
                if(defensor == DragonType.Tierra) return 2.0;
                if(defensor == DragonType.Fuego) return 0.5;
                break;

            case DragonType.Tierra:
                if(defensor == DragonType.Electrico) return 2.0;
                if(defensor == DragonType.Hielo) return 0.5;
                break;

            case DragonType.Aire:
                if(defensor == DragonType.Fuego) return 1.2;
                if(defensor == DragonType.Tierra) return 0.8;
                break;

            case DragonType.Electrico:
                if(defensor == DragonType.Aire) return 2.0;
                if(defensor == DragonType.Tierra) return 0.5;
                break;
        }

        return 1.0; // Neutral
    }
}