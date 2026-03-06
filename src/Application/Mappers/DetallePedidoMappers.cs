using FoodCampus.src.Infrastructure.Models;
using FoodCampus.src.Entities;
using FoodCampus.src.Application.DTOs;

namespace FoodCampus.src.Application.Mappers;

public static class DetallePedidoMappers
{
    // Map from Infrastructure Model to Domain Entity
    public static DetallePedido? ToDomain(this DetallePedidoModel? model)
    {
        if (model == null) return null;

        return new DetallePedido(
            model.IdDetalle,
            model.PedidoId,
            model.IdPlatillo,
            model.Cantidad,
            model.Subtotal
        );
    }

    // Map from Domain Entity to DTO
    public static DetallePedidoDto? ToDto(this DetallePedido? entity)
    {
        if (entity == null) return null;

        return new DetallePedidoDto(
            entity.IdDetalle,
            entity.IdPlatillo,
            entity.Cantidad,
            entity.Subtotal
        );
    }
}
