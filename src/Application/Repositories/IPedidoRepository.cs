using FoodCampus.src.Entities;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace FoodCampus.src.Application.Repositories;

public interface IPedidoRepository
{
    Task<Pedido?> GetByIdAsync(int id);
    Task<IEnumerable<Pedido>> GetAllAsync();
    Task<int> AddAsync(Pedido pedido, IEnumerable<DetallePedido> detalles);
    // Potentially add Update and Delete for Pedido if needed, but not specified in prompt
}
