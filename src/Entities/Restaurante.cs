using System;
using System.Diagnostics.CodeAnalysis;

namespace FoodCampus.src.Entities;

public class Restaurante
{
    public int Id { get; init; }
    public required string Nombre { get; set; }
    public string? Especialidad { get; set; }
    public TimeSpan? HorarioApertura { get; set; }
    public TimeSpan? HorarioCierre { get; set; }

    [SetsRequiredMembers]
    public Restaurante(int id, string nombre, string? especialidad, TimeSpan? horarioApertura, TimeSpan? horarioCierre)
    {
        Id = id;
        Nombre = nombre;
        Especialidad = especialidad;
        HorarioApertura = horarioApertura;
        HorarioCierre = horarioCierre;
    }
}
