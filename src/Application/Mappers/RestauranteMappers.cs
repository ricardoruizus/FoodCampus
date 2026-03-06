using FoodCampus.src.Infrastructure.Models;
using FoodCampus.src.Entities;
using FoodCampus.src.Application.DTOs;
using System;

namespace FoodCampus.src.Application.Mappers;

public static class RestauranteMappers
{
    // Map from Infrastructure Model to Domain Entity
    public static Restaurante? ToDomain(this RestauranteModel? model)
    {
        if (model == null) return null;

        return new Restaurante(
            model.Id,
            model.Nombre,
            model.Especialidad,
            model.HorarioApertura,
            model.HorarioCierre
        );
    }

    // Map from Domain Entity to DTO
    public static RestauranteDto? ToDto(this Restaurante? entity)
    {
        if (entity == null) return null;

        string? horarioOperacion = null;
        if (entity.HorarioApertura.HasValue && entity.HorarioCierre.HasValue)
        {
            horarioOperacion = $@"{entity.HorarioApertura.Value:hh\:mm} - {entity.HorarioCierre.Value:hh\:mm}";
        }

        return new RestauranteDto(
            entity.Id,
            entity.Nombre,
            entity.Especialidad,
            horarioOperacion
        );
    }
}
