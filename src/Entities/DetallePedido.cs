namespace FoodCampus.src.Entities;

public class DetallePedido
{
    public int IdDetalle { get; init; }
    public int PedidoId { get; init; }
    public int IdPlatillo { get; init; }

    private int _cantidad;
    public int Cantidad
    {
        get => _cantidad;
        set
        {
            if (value <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(Cantidad), "La cantidad debe ser mayor que cero.");
            }
            _cantidad = value;
        }
    }

    public decimal Subtotal { get; set; }

    public DetallePedido(int idDetalle, int pedidoId, int idPlatillo, int cantidad, decimal subtotal)
    {
        IdDetalle = idDetalle;
        PedidoId = pedidoId;
        IdPlatillo = idPlatillo;
        Cantidad = cantidad; // This will use the setter and its validation
        Subtotal = subtotal;
    }
}
