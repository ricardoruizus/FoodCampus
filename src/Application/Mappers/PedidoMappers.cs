using FoodCampus.src.Infrastructure.Models;
using FoodCampus.src.Entities;
using FoodCampus.src.Application.DTOs;
using System.Linq; // Keep System.Linq if needed elsewhere in the file.
using System.Collections.Generic; // Added for List<DetallePedidoDto>

namespace FoodCampus.src.Application.Mappers;

public static class PedidoMappers
{
    // Map from Infrastructure Model to Domain Entity
    public static Pedido? ToDomain(this PedidoModel? model)
    {
        if (model == null) return null;

        return new Pedido(
            model.Id,
            model.IdUsuario,
            model.FechaPedido,
            model.CostoEnvio
        );
    }

    // Map from Domain Entity to DTO
    public static PedidoDto? ToDto(this Pedido? entity, List<DetallePedidoDto>? detalles = null)
    {
        if (entity == null) return null;

        return new PedidoDto(
            entity.Id,
            entity.IdUsuario,
            entity.FechaPedido,
            entity.CostoEnvio,
            detalles ?? new List<DetallePedidoDto>()
        );
    }
}
