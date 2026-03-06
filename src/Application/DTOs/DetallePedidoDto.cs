namespace FoodCampus.src.Application.DTOs;

public record DetallePedidoDto(int IdDetalle, int IdPlatillo, int Cantidad, decimal Subtotal);
