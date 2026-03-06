namespace FoodCampus.src.Entities;

public class Pedido
{
    public int Id { get; init; }
    public int IdUsuario { get; set; }
    public DateTime FechaPedido { get; set; }

    private decimal _costoEnvio;
    public decimal CostoEnvio
    {
        get => _costoEnvio;
        set
        {
            if (value < 0)
            {
                throw new ArgumentOutOfRangeException(nameof(CostoEnvio), "El costo de envío no puede ser negativo.");
            }
            _costoEnvio = value;
        }
    }

    public Pedido(int id, int idUsuario, DateTime fechaPedido, decimal costoEnvio)
    {
        Id = id;
        IdUsuario = idUsuario;
        FechaPedido = fechaPedido;
        CostoEnvio = costoEnvio; // This will use the setter and its validation
    }
}
