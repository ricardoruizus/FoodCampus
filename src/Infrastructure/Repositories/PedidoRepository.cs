using FoodCampus.src.Application.Repositories;
using FoodCampus.src.Entities;
using FoodCampus.src.Infrastructure.Models;
using FoodCampus.src.Application.Mappers;
using Dapper;
using Microsoft.Data.SqlClient;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Transactions; // For TransactionScope

namespace FoodCampus.src.Infrastructure.Repositories;

public class PedidoRepository : IPedidoRepository
{
    private readonly string _connectionString;

    public PedidoRepository(string connectionString = "Data Source=.;Initial Catalog=rruiz_UTM;Integrated Security=True;TrustServerCertificate=True")
    {
        _connectionString = connectionString;
    }

    public async Task<Pedido?> GetByIdAsync(int id)
    {
        // This method could be expanded to load details if needed, for now just the header
        var sql = "SELECT IdPedido AS Id, IdUsuario, FechaHora AS FechaPedido, CostoEnvio FROM Pedido WHERE IdPedido = @Id";
        using (var connection = new SqlConnection(_connectionString))
        {
            var model = await connection.QueryFirstOrDefaultAsync<PedidoModel>(sql, new { Id = id });
            return model?.ToDomain();
        }
    }

    public async Task<IEnumerable<Pedido>> GetAllAsync()
    {
        var sql = "SELECT IdPedido AS Id, IdUsuario, FechaHora AS FechaPedido, CostoEnvio FROM Pedido";
        using (var connection = new SqlConnection(_connectionString))
        {
            var models = await connection.QueryAsync<PedidoModel>(sql);
            return models.Select(m => m.ToDomain())!;
        }
    }

    public async Task<int> AddAsync(Pedido pedido, IEnumerable<DetallePedido> detalles)
    {
        var pedidoId = 0;
        using (var scope = new TransactionScope(TransactionScopeAsyncFlowOption.Enabled))
        {
            using (var connection = new SqlConnection(_connectionString))
            {
                await connection.OpenAsync();

                // Insert Pedido
                var pedidoSql = @"
                    INSERT INTO Pedido (IdUsuario, FechaHora, CostoEnvio)
                    VALUES (@IdUsuario, @FechaPedido, @CostoEnvio);
                    SELECT CAST(SCOPE_IDENTITY() as int);";
                pedidoId = await connection.ExecuteScalarAsync<int>(pedidoSql, new
                {
                    pedido.IdUsuario,
                    pedido.FechaPedido,
                    pedido.CostoEnvio
                });

                // Insert DetallePedido
                var detalleSql = @"
                    INSERT INTO DetallePedido (IdPedido, IdPlatillo, Cantidad, Subtotal)
                    VALUES (@IdPedido, @IdPlatillo, @Cantidad, @Subtotal);";
                foreach (var detalle in detalles)
                {
                    await connection.ExecuteAsync(detalleSql, new
                    {
                        IdPedido = pedidoId,
                        detalle.IdPlatillo,
                        detalle.Cantidad,
                        detalle.Subtotal
                    });
                }
            }
            scope.Complete();
        }
        return pedidoId;
    }
}
