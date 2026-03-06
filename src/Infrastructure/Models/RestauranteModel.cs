using System;
using System.ComponentModel.DataAnnotations.Schema;

namespace FoodCampus.src.Infrastructure.Models;

public class RestauranteModel
{
    // Mapped directly to SQL DDL: Restaurante (Id, Nombre, Especialidad, HorarioApertura, HorarioCierre)
    public int Id { get; set; }
    public string Nombre { get; set; } = string.Empty;
    public string? Especialidad { get; set; }
    public TimeSpan? HorarioApertura { get; set; }
    public TimeSpan? HorarioCierre { get; set; }
}
