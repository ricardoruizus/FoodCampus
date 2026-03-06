using System;
using System.ComponentModel.DataAnnotations.Schema;

namespace FoodCampus.src.Infrastructure.Models;

public class PedidoModel
{
    // Mapped directly to SQL DDL: Pedido (Id, IdUsuario, FechaPedido, CostoEnvio)
    public int Id { get; set; }
    public int IdUsuario { get; set; }
    public DateTime FechaPedido { get; set; }
    public decimal CostoEnvio { get; set; }
}
