using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.Data.SqlClient; // For SQL specific exceptions
using System.Data; // For SqlException.Number
using FoodCampus.src.Application.Repositories;
using FoodCampus.src.Infrastructure.Repositories;
using FoodCampus.src.Application.Services;
using FoodCampus.src.Application.DTOs;
using FoodCampus.src.Application.Exceptions;
using FoodCampus.src.Entities; // Needed for Restaurant entity in PlaceOrder

namespace FoodCampus
{
    public class Program
    {
        // Connection string should ideally come from configuration
        private const string ConnectionString = "Data Source=rruiz_UTM.mssql.somee.com;Initial Catalog=rruiz_UTM;User ID=rruiz;Password=1029384756;Encrypt=False;TrustServerCertificate=True;";

        public static async Task Main(string[] args)
        {
            var host = CreateHostBuilder(args).Build();

            using (var scope = host.Services.CreateScope())
            {
                var serviceProvider = scope.ServiceProvider;
                var servicioCatalogo = serviceProvider.GetRequiredService<ServicioCatalogo>();
                var servicioPedidos = serviceProvider.GetRequiredService<ServicioPedidos>();

                await RunMenu(servicioCatalogo, servicioPedidos);
            }
        }

        public static IHostBuilder CreateHostBuilder(string[] args) =>
            Host.CreateDefaultBuilder(args)
                .ConfigureServices((hostContext, services) =>
                {
                    // Register repositories
                    // Note: Unbound Generics as mentioned in prompt would be for IRepository<T>, not for specific repositories
                    services.AddSingleton<IRestauranteRepository>(new RestauranteRepository(ConnectionString));
                    services.AddSingleton<IPedidoRepository>(new PedidoRepository(ConnectionString));

                    // Register services
                    services.AddTransient<ServicioCatalogo>();
                    services.AddTransient<ServicioPedidos>();
                });

        private static async Task RunMenu(ServicioCatalogo servicioCatalogo, ServicioPedidos servicioPedidos)
        {
            bool running = true;
            while (running)
            {
                Console.ForegroundColor = ConsoleColor.Cyan;
                Console.WriteLine("\n--- FoodCampus Console App ---");
                Console.WriteLine("1. Registrar Restaurante");
                Console.WriteLine("2. Consultar Catálogo de Restaurantes");
                Console.WriteLine("3. Crear Pedido Maestro-Detalle");
                Console.WriteLine("4. Ver Pedidos Registrados");
                Console.WriteLine("5. Salir");
                Console.Write("Seleccione una opción: ");
                Console.ResetColor();

                string? input = Console.ReadLine();

                if (int.TryParse(input, out int choice))
                {
                    try
                    {
                        switch (choice)
                        {
                            case 1:
                                await RegistrarRestaurante(servicioCatalogo);
                                break;
                            case 2:
                                await ConsultarCatalogo(servicioCatalogo);
                                break;
                            case 3:
                                await CrearPedido(servicioPedidos, servicioCatalogo); // Pass servicioCatalogo for restaurant lookup
                                break;
                            case 4:
                                await VerPedidosRegistrados(servicioPedidos);
                                break;
                            case 5:
                                running = false;
                                Console.ForegroundColor = ConsoleColor.Green;
                                Console.WriteLine("Saliendo de la aplicación. ¡Hasta luego!");
                                Console.ResetColor();
                                break;
                            default:
                                Console.ForegroundColor = ConsoleColor.Yellow;
                                Console.WriteLine("Opción no válida. Intente de nuevo.");
                                Console.ResetColor();
                                break;
                        }
                    }
                    catch (SqlException ex) when (ex.Number == -2 || ex.Number == 1217 || ex.Number == 10060) // Common SQL Timeout/Connection errors
                    {
                        Console.ForegroundColor = ConsoleColor.Red;
                        Console.WriteLine($"Error de conexión/timeout con la base de datos (Somee): {ex.Message}");
                        Console.WriteLine("Por favor, intente de nuevo más tarde.");
                        Console.ResetColor();
                    }
                    catch (BusinessRuleException ex)
                    {
                        Console.ForegroundColor = ConsoleColor.Red;
                        Console.WriteLine($"Error de negocio: {ex.Message}");
                        Console.ResetColor();
                    }
                    catch (Exception ex)
                    {
                        Console.ForegroundColor = ConsoleColor.Red;
                        Console.WriteLine($"Ocurrió un error inesperado: {ex.Message}");
                        Console.ResetColor();
                    }
                }
                else
                {
                    Console.ForegroundColor = ConsoleColor.Yellow;
                    Console.WriteLine("Entrada no válida. Por favor, ingrese un número.");
                    Console.ResetColor();
                }

                if (running)
                {
                    Console.ForegroundColor = ConsoleColor.DarkGray;
                    Console.WriteLine("\nPresione cualquier tecla para continuar...");
                    Console.ResetColor();
                    Console.ReadKey();
                }
            }
        }

        private static async Task VerPedidosRegistrados(ServicioPedidos servicioPedidos)
        {
            Console.ForegroundColor = ConsoleColor.Blue;
            Console.WriteLine("\n--- Pedidos Registrados ---");
            var pedidos = await servicioPedidos.GetAllPedidosAsync();

            if (!pedidos.Any())
            {
                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.WriteLine("No hay pedidos registrados.");
                Console.ResetColor();
                return;
            }

            foreach (var p in pedidos)
            {
                Console.ForegroundColor = ConsoleColor.White;
                Console.WriteLine($"Pedido ID: {p.Id}, Usuario ID: {p.IdUsuario}, Fecha: {p.FechaPedido.ToShortDateString()} {p.FechaPedido.ToShortTimeString()}, Costo Envío: {p.CostoEnvio:C}");
                Console.WriteLine("  Detalles:");
                foreach (var dp in p.Detalles)
                {
                    Console.WriteLine($"    - Platillo ID: {dp.IdPlatillo}, Cantidad: {dp.Cantidad}, Subtotal: {dp.Subtotal:C}");
                }
                Console.WriteLine($"  Total del Pedido: {p.Detalles.Sum(dp => dp.Subtotal) + p.CostoEnvio:C}");
                Console.ResetColor();
                Console.WriteLine("--------------------");
            }
        }

        private static async Task RegistrarRestaurante(ServicioCatalogo servicioCatalogo)
        {
            Console.ForegroundColor = ConsoleColor.Blue;
            Console.WriteLine("\n--- Registrar Nuevo Restaurante ---");
            Console.Write("Nombre: ");
            string? nombre = Console.ReadLine();
            if (string.IsNullOrWhiteSpace(nombre))
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("El nombre del restaurante no puede estar vacío.");
                Console.ResetColor();
                return;
            }

            Console.Write("Especialidad (opcional): ");
            string? especialidad = Console.ReadLine();

            Console.Write("Horario de Apertura (HH:mm, opcional): ");
            TimeSpan? horarioApertura = null;
            string? aperturaStr = Console.ReadLine();
            if (!string.IsNullOrWhiteSpace(aperturaStr) && TimeSpan.TryParse(aperturaStr, out TimeSpan ha))
            {
                horarioApertura = ha;
            }
            else if (!string.IsNullOrWhiteSpace(aperturaStr))
            {
                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.WriteLine("Formato de hora de apertura inválido. Se ignorará.");
                Console.ResetColor();
            }

            Console.Write("Horario de Cierre (HH:mm, opcional): ");
            TimeSpan? horarioCierre = null;
            string? cierreStr = Console.ReadLine();
            if (!string.IsNullOrWhiteSpace(cierreStr) && TimeSpan.TryParse(cierreStr, out TimeSpan hc))
            {
                horarioCierre = hc;
            }
            else if (!string.IsNullOrWhiteSpace(cierreStr))
            {
                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.WriteLine("Formato de hora de cierre inválido. Se ignorará.");
                Console.ResetColor();
            }
            
            var nuevoRestaurante = new Restaurante(0, nombre, especialidad, horarioApertura, horarioCierre); // ID 0 will be ignored by AddAsync
            int idGenerado = await servicioCatalogo.AddAsync(nuevoRestaurante); 
            
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine($"Restaurante '{nombre}' registrado con ID: {idGenerado}");
            Console.ResetColor();
        }

        private static async Task ConsultarCatalogo(ServicioCatalogo servicioCatalogo)
        {
            Console.ForegroundColor = ConsoleColor.Blue;
            Console.WriteLine("\n--- Catálogo de Restaurantes ---");
            var restaurantes = await servicioCatalogo.GetAllRestaurantesAsync();

            if (!restaurantes.Any())
            {
                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.WriteLine("No hay restaurantes registrados.");
                Console.ResetColor();
                return;
            }

            foreach (var r in restaurantes)
            {
                Console.ForegroundColor = ConsoleColor.White;
                Console.WriteLine($"ID: {r.Id}, Nombre: {r.Nombre}, Especialidad: {r.Especialidad ?? "N/A"}");
                Console.WriteLine($"  Horario: {r.HorarioOperacion ?? "No definido"}");
                // Check if open using the domain extension
                var domainRestaurante = await servicioCatalogo.GetRestauranteByIdAsync(r.Id); 
                if (domainRestaurante != null && domainRestaurante.EstaAbierto())
                {
                    Console.ForegroundColor = ConsoleColor.Green;
                    Console.WriteLine("  (Abierto ahora)");
                }
                else
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine("  (Cerrado ahora)");
                }
                Console.ResetColor();
                Console.WriteLine("--------------------");
            }
        }

        private static async Task CrearPedido(ServicioPedidos servicioPedidos, ServicioCatalogo servicioCatalogo)
        {
            Console.ForegroundColor = ConsoleColor.Blue;
            Console.WriteLine("\n--- Crear Nuevo Pedido ---");

            // Display restaurant catalog first
            await ConsultarCatalogo(servicioCatalogo);

            Console.Write("Ingrese el ID del Restaurante para el pedido: ");
            if (!int.TryParse(Console.ReadLine(), out int restauranteId))
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("ID de restaurante inválido.");
                Console.ResetColor();
                return;
            }

            var restaurante = await servicioCatalogo.GetRestauranteByIdAsync(restauranteId);
            if (restaurante == null)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine($"No se encontró el restaurante con ID {restauranteId}.");
                Console.ResetColor();
                return;
            }

            // Check if the restaurant is closed before proceeding
            if (!restaurante.EstaAbierto())
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("El restaurante está cerrado en este momento.");
                Console.ResetColor();
                return;
            }

            Console.ForegroundColor = ConsoleColor.White;
            Console.WriteLine($"Creando pedido para: {restaurante.Nombre} (ID: {restaurante.Id})");
            Console.ResetColor();

            // Simple user ID for the order
            Console.Write("ID de Usuario para el pedido (ej. 101): ");
            if (!int.TryParse(Console.ReadLine(), out int userId))
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("ID de usuario inválido.");
                Console.ResetColor();
                return;
            }

            Console.Write("Costo de Envío (ej. 2.50): ");
            if (!decimal.TryParse(Console.ReadLine(), out decimal costoEnvio))
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("Costo de envío inválido.");
                Console.ResetColor();
                return;
            }
            
            var pedidoDto = new PedidoDto(0, userId, DateTime.Now, costoEnvio, new List<DetallePedidoDto>()); // IdPedido 0, details added later

            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine("\n--- Agregar Detalles del Pedido ---");
            var detalles = new List<DetallePedidoDto>();
            bool addingDetails = true;
            while (addingDetails)
            {
                Console.Write("ID de Platillo (ej. 1001, 0 para terminar): ");
                if (!int.TryParse(Console.ReadLine(), out int platilloId) || platilloId == 0)
                {
                    addingDetails = false;
                    break;
                }

                Console.Write($"Cantidad para Platillo {platilloId}: ");
                if (!int.TryParse(Console.ReadLine(), out int cantidad) || cantidad <= 0)
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine("Cantidad inválida. Debe ser un número positivo.");
                    Console.ResetColor();
                    continue;
                }

                Console.Write($"Subtotal para Platillo {platilloId} (ej. 9.99): ");
                if (!decimal.TryParse(Console.ReadLine(), out decimal subtotal))
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine("Subtotal inválido.");
                    Console.ResetColor();
                    continue;
                }

                detalles.Add(new DetallePedidoDto(0, platilloId, cantidad, subtotal)); // IdDetalle 0
                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine("Detalle agregado. Agregue otro o ingrese 0 para ID de Platillo para terminar.");
                Console.ResetColor();
            }

            if (!detalles.Any())
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("El pedido debe tener al menos un detalle. Cancelando pedido.");
                Console.ResetColor();
                return;
            }

            try
            {
                var generatedPedidoId = await servicioPedidos.PlaceOrderAsync(restauranteId, pedidoDto, detalles);
                
                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine($"Pedido creado exitosamente con ID: {generatedPedidoId}");
                Console.ResetColor();
            }
            catch (RestaurantClosedException ex)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine($"No se pudo crear el pedido: {ex.Message}");
                Console.ResetColor();
            }
        }
    }
}
