using System;
using System.ComponentModel.DataAnnotations.Schema;

namespace FoodCampus.src.Infrastructure.Models;

public class DetallePedidoModel
{
    // Mapped directly to SQL DDL: DetallePedido (IdDetalle, PedidoId, IdPlatillo, Cantidad, Subtotal)
    public int IdDetalle { get; set; }
    public int PedidoId { get; set; }
    public int IdPlatillo { get; set; }
    public int Cantidad { get; set; }
    public decimal Subtotal { get; set; }
}
