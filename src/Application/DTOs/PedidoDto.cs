using System;
using System.Collections.Generic;

namespace FoodCampus.src.Application.DTOs;

public record PedidoDto(int Id, int IdUsuario, DateTime FechaPedido, decimal CostoEnvio, List<DetallePedidoDto> Detalles);
