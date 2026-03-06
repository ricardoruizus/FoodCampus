using System;

namespace FoodCampus.src.Entities;

public static class RestauranteExtensions
{
    public static bool EstaAbierto(this Restaurante restaurante)
    {
        if (!restaurante.HorarioApertura.HasValue || !restaurante.HorarioCierre.HasValue)
        {
            // If hours are not defined, assume not open.
            return false;
        }

        TimeSpan ahora = DateTime.Now.TimeOfDay;
        TimeSpan apertura = restaurante.HorarioApertura.Value;
        TimeSpan cierre = restaurante.HorarioCierre.Value;

        // Handle cases where closing time is on the next day (e.g., opens 22:00, closes 02:00)
        if (apertura <= cierre)
        {
            return ahora >= apertura && ahora <= cierre;
        }
        else
        {
            // Operating overnight
            return ahora >= apertura || ahora <= cierre;
        }
    }
}
