using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Configuration;
using UtmMarket.Infrastructure;
using UtmMarket.Application;
using UtmMarket.Core.UseCases;
using UtmMarket.Core.Entities;
using UtmMarket.Core.Repositories;

var builder = Host.CreateApplicationBuilder(args);

// Asegurar que se carguen los User Secrets en el entorno de Desarrollo
if (builder.Environment.IsDevelopment())
{
    builder.Configuration.AddUserSecrets<Program>();
}

builder.Services.AddInfrastructure(builder.Configuration);
builder.Services.AddApplication();

using IHost host = builder.Build();

bool exit = false;

while (!exit)
{
    Console.Clear();
    Console.WriteLine("""
    ***************************************************
    *           UTM MARKET - ARQUITECTURA LIMPIA      *
    *               .NET 10 | C# 14 | AOT             *
    ***************************************************
    1. Listar todos los productos
    2. Buscar producto por ID
    3. Registrar nuevo producto
    4. Buscar cliente por Email
    5. Registrar nuevo cliente
    6. Alertas de Inventario
    7. Consultar ventas por fecha
    8. Listar todos los clientes
    9. Registrar nueva venta
    10. Salir
    ***************************************************
    """);
    Console.Write("Seleccione una opción: ");

    var option = Console.ReadLine();

    // Procesar opciones dentro de un scope manual para servicios Scoped (Use Cases)
    using var scope = host.Services.CreateScope();
    var provider = scope.ServiceProvider;

    try
    {
        switch (option)
        {
            case "1":
                await ListAllProductsAsync(provider.GetRequiredService<IGetAllProductsUseCase>());
                break;
            case "2":
                await FindProductByIdAsync(provider.GetRequiredService<IGetProductByIdUseCase>());
                break;
            case "3":
                await RegisterProductAsync(provider.GetRequiredService<ICreateProductUseCase>());
                break;
            case "4":
                await FindCustomerByEmailAsync(provider.GetRequiredService<IFindCustomerByEmailUseCase>());
                break;
            case "5":
                await RegisterCustomerAsync(provider.GetRequiredService<IRegisterCustomerUseCase>());
                break;
            case "6":
                await ShowLowStockAlertsAsync(provider.GetRequiredService<ILowStockAlertUseCase>());
                break;
            case "7":
                await SearchSalesByDateRangeAsync(provider.GetRequiredService<IFetchSalesByFilterUseCase>());
                break;
            case "8":
                await ListAllCustomersAsync(provider.GetRequiredService<IFetchAllCustomersUseCase>());
                break;
            case "9":
                await CreateNewSaleAsync(
                    provider.GetRequiredService<ICreateSaleUseCase>(),
                    provider.GetRequiredService<IGetProductByIdUseCase>());
                break;
            case "10":
                exit = true;
                break;
            default:
                Console.WriteLine("Opción inválida. Presione cualquier tecla para intentar de nuevo.");
                Console.ReadKey();
                break;
        }
    }
    catch (Exception ex)
    {
        Console.WriteLine($"\n[ERROR]: {ex.Message}");
        Console.WriteLine("Presione cualquier tecla para regresar al menú.");
        Console.ReadKey();
    }
}

async Task ListAllCustomersAsync(IFetchAllCustomersUseCase useCase)
{
    Console.WriteLine("\n--- LISTA DE CLIENTES ---");
    Console.WriteLine("{0,-5} | {1,-30} | {2,-30} | {3,-10}", "ID", "Nombre Completo", "Email", "Estado");
    Console.WriteLine(new string('-', 85));

    var customers = await useCase.ExecuteAsync();
    foreach (var customer in customers)
    {
        Console.WriteLine("{0,-5} | {1,-30} | {2,-30} | {3,-10}", 
            customer.CustomerId, 
            customer.FullName.Length > 30 ? customer.FullName[..27] + "..." : customer.FullName, 
            customer.Email.Length > 30 ? customer.Email[..27] + "..." : customer.Email, 
            customer.IsActive ? "Activo" : "Inactivo");
    }
    Console.WriteLine("\nPresione cualquier tecla para regresar.");
    Console.ReadKey();
}

async Task ListAllProductsAsync(IGetAllProductsUseCase useCase)
{
    Console.WriteLine("\n--- CATÁLOGO DE PRODUCTOS ---");
    Console.WriteLine("{0,-5} | {1,-20} | {2,-10} | {3,-10} | {4,-8} | {5,-5}", "ID", "Nombre", "SKU", "Marca", "Precio", "Stock");
    Console.WriteLine(new string('-', 75));

    await foreach (var product in useCase.ExecuteAsync())
    {
        Console.WriteLine("{0,-5} | {1,-20} | {2,-10} | {3,-10} | {4,10:C} | {5,5}", 
            product.ProductID, 
            product.Name.Length > 20 ? product.Name[..17] + "..." : product.Name, 
            product.SKU, 
            product.Brand, 
            product.Price, 
            product.Stock);
    }
    Console.WriteLine("\nPresione cualquier tecla para regresar.");
    Console.ReadKey();
}

async Task FindProductByIdAsync(IGetProductByIdUseCase useCase)
{
    Console.Write("\nIngrese el ID del Producto: ");
    if (!int.TryParse(Console.ReadLine(), out int id))
    {
        Console.WriteLine("ID inválido. Debe ser un número entero.");
        Console.ReadKey();
        return;
    }

    var product = await useCase.ExecuteAsync(id);
    if (product == null)
    {
        Console.WriteLine($"Producto con ID {id} no encontrado.");
    }
    else
    {
        Console.WriteLine("\nDetalles del Producto:");
        Console.WriteLine($"ID:      {product.ProductID}");
        Console.WriteLine($"Nombre:    {product.Name}");
        Console.WriteLine($"SKU:     {product.SKU}");
        Console.WriteLine($"Marca:   {product.Brand}");
        Console.WriteLine($"Precio:   {product.Price:C}");
        Console.WriteLine($"Stock:   {product.Stock}");
    }
    Console.WriteLine("\nPresione cualquier tecla para regresar.");
    Console.ReadKey();
}

async Task RegisterProductAsync(ICreateProductUseCase useCase)
{
    Console.WriteLine("\n--- REGISTRO DE NUEVO PRODUCTO ---");

    Console.Write("Nombre: ");
    string name = Console.ReadLine() ?? string.Empty;

    Console.Write("SKU: ");
    string sku = Console.ReadLine() ?? string.Empty;

    Console.Write("Marca: ");
    string brand = Console.ReadLine() ?? string.Empty;

    Console.Write("Precio: ");
    if (!decimal.TryParse(Console.ReadLine(), out decimal price))
    {
        throw new ArgumentException("El precio debe ser un número decimal válido.");
    }

    Console.Write("Stock: ");
    if (!int.TryParse(Console.ReadLine(), out int stock))
    {
        throw new ArgumentException("El stock debe ser un número entero.");
    }

    // Creando Producto de Dominio (ID es 0 para creación)
    var newProduct = new Product(0, name, sku, brand, price, stock);
    
    int generatedId = await useCase.ExecuteAsync(newProduct);
    
    Console.WriteLine($"\nÉXITO: Producto registrado con ID: {generatedId}");
    Console.WriteLine("Presione cualquier tecla para regresar.");
    Console.ReadKey();
}

async Task FindCustomerByEmailAsync(IFindCustomerByEmailUseCase useCase)
{
    Console.Write("\nIngrese el Email del Cliente: ");
    string email = Console.ReadLine() ?? string.Empty;

    var customer = await useCase.ExecuteAsync(email);
    if (customer == null)
    {
        Console.WriteLine($"Cliente con email {email} no encontrado.");
    }
    else
    {
        Console.WriteLine("\nDetalles del Cliente:");
        Console.WriteLine($"ID:        {customer.CustomerId}");
        Console.WriteLine($"Nombre Completo: {customer.FullName}");
        Console.WriteLine($"Email:     {customer.Email}");
        Console.WriteLine($"Estado:    {(customer.IsActive ? "Activo" : "Inactivo")}");
    }
    Console.WriteLine("\nPresione cualquier tecla para regresar.");
    Console.ReadKey();
}

async Task RegisterCustomerAsync(IRegisterCustomerUseCase useCase)
{
    Console.WriteLine("\n--- REGISTRO DE NUEVO CLIENTE ---");

    Console.Write("Nombre Completo: ");
    string fullName = Console.ReadLine() ?? string.Empty;

    Console.Write("Email: ");
    string email = Console.ReadLine() ?? string.Empty;

    var newCustomer = new Customer(0, fullName, email);
    
    int generatedId = await useCase.ExecuteAsync(newCustomer);
    
    Console.WriteLine($"\nÉXITO: Cliente registrado con ID: {generatedId}");
    Console.WriteLine("Presione cualquier tecla para regresar.");
    Console.ReadKey();
}

async Task ShowLowStockAlertsAsync(ILowStockAlertUseCase useCase)
{
    Console.WriteLine("\n--- ALERTAS DE INVENTARIO ---");
    Console.Write("Ingrese el umbral de stock: ");
    if (!int.TryParse(Console.ReadLine(), out int threshold))
    {
        throw new ArgumentException("El umbral debe ser un número entero.");
    }

    Console.WriteLine($"\nProductos con stock <= {threshold}:");
    Console.WriteLine("{0,-5} | {1,-20} | {2,-10} | {3,-5}", "ID", "Nombre", "SKU", "Stock");
    Console.WriteLine(new string('-', 50));

    bool found = false;
    await foreach (var product in useCase.ExecuteAsync(threshold))
    {
        found = true;
        Console.WriteLine("{0,-5} | {1,-20} | {2,-10} | {3,5}", 
            product.ProductID, 
            product.Name.Length > 20 ? product.Name[..17] + "..." : product.Name, 
            product.SKU, 
            product.Stock);
    }

    if (!found)
    {
        Console.WriteLine("No se encontraron productos por debajo del umbral especificado.");
    }

    Console.WriteLine("\nPresione cualquier tecla para regresar.");
    Console.ReadKey();
}

async Task SearchSalesByDateRangeAsync(IFetchSalesByFilterUseCase useCase)
{
    Console.WriteLine("\n--- HISTORIAL DE VENTAS POR RANGO DE FECHAS ---");
    
    Console.Write("Fecha de Inicio (yyyy-MM-dd): ");
    if (!DateTime.TryParse(Console.ReadLine(), out DateTime startDate))
    {
        throw new ArgumentException("Formato de Fecha de Inicio inválido.");
    }

    Console.Write("Fecha de Fin (yyyy-MM-dd): ");
    if (!DateTime.TryParse(Console.ReadLine(), out DateTime endDate))
    {
        throw new ArgumentException("Formato de Fecha de Fin inválido.");
    }

    if (startDate > endDate)
    {
        throw new ArgumentException("La Fecha de Inicio no puede ser mayor que la Fecha de Fin.");
    }

    var filter = new SaleFilter(StartDate: startDate, EndDate: endDate);

    Console.WriteLine($"\nVentas desde {startDate:yyyy-MM-dd} hasta {endDate:yyyy-MM-dd}:");
    Console.WriteLine("{0,-20} | {1,-20} | {2,-15}", "Folio", "Fecha", "Monto Total");
    Console.WriteLine(new string('-', 60));

    bool found = false;
    await foreach (var sale in useCase.ExecuteAsync(filter))
    {
        found = true;
        Console.WriteLine("{0,-20} | {1,-20:yyyy-MM-dd HH:mm} | {2,15:C}", 
            sale.Folio, 
            sale.SaleDate, 
            sale.TotalSale);
    }

    if (!found)
    {
        Console.WriteLine("No se encontraron ventas en el rango especificado.");
    }

    Console.WriteLine("\nPresione cualquier tecla para regresar.");
    Console.ReadKey();
}

async Task CreateNewSaleAsync(ICreateSaleUseCase createSaleUseCase, IGetProductByIdUseCase getProductUseCase)
{
    Console.WriteLine("\n--- REGISTRO DE NUEVA VENTA ---");
    
    string folio = $"V{DateTime.Now:yyyyMMddHHmmss}";
    var sale = new Sale(0, folio);

    Console.Write("Fecha de la venta (yyyy-MM-dd) [Enter para Hoy]: ");
    string dateInput = Console.ReadLine() ?? string.Empty;
    if (!string.IsNullOrWhiteSpace(dateInput) && DateTime.TryParse(dateInput, out DateTime saleDate))
    {
        sale.SaleDate = saleDate;
    }

    bool addingProducts = true;
    while (addingProducts)
    {
        Console.Write("\nIngrese ID del Producto (o 'f' para finalizar): ");
        string input = Console.ReadLine() ?? string.Empty;
        if (input.ToLower() == "f") break;

        if (!int.TryParse(input, out int productId))
        {
            Console.WriteLine("ID inválido.");
            continue;
        }

        var product = await getProductUseCase.ExecuteAsync(productId);
        if (product == null)
        {
            Console.WriteLine("Producto no encontrado.");
            continue;
        }

        Console.WriteLine($"Producto: {product.Name} | Precio: {product.Price:C} | Stock: {product.Stock}");
        Console.Write("Cantidad a vender: ");
        if (!int.TryParse(Console.ReadLine(), out int qty) || qty <= 0)
        {
            Console.WriteLine("Cantidad inválida.");
            continue;
        }

        if (qty > product.Stock)
        {
            Console.WriteLine($"Stock insuficiente. Solo hay {product.Stock} disponibles.");
            continue;
        }

        sale.AddDetail(product, qty);
        Console.WriteLine("Producto agregado.");
    }

    if (sale.Details.Count == 0)
    {
        Console.WriteLine("No se agregaron productos. Venta cancelada.");
        Console.ReadKey();
        return;
    }

    var registeredSale = await createSaleUseCase.ExecuteAsync(sale);

    // Render Ticket
    Console.Clear();
    Console.WriteLine("------ TICKET DE VENTA ------");
    Console.WriteLine($"Folio: {registeredSale.Folio}");
    Console.WriteLine($"Fecha: {registeredSale.SaleDate:yyyy-MM-dd}");
    Console.WriteLine();
    Console.WriteLine("{0,-20} | {1,-5} | {2,-10} | {3,-10}", "Producto", "Cant", "Precio", "Subtotal");
    Console.WriteLine(new string('-', 55));

    foreach (var detail in registeredSale.Details)
    {
        Console.WriteLine("{0,-20} | {1,5} | {2,10:C} | {3,10:C}", 
            detail.Product.Name.Length > 20 ? detail.Product.Name[..17] + "..." : detail.Product.Name, 
            detail.Quantity, 
            detail.UnitPrice, 
            detail.TotalDetail);
    }

    Console.WriteLine(new string('-', 55));
    Console.WriteLine("{0,40} | {1,10:C}", "TOTAL", registeredSale.TotalSale);
    Console.WriteLine("-----------------------------");
    Console.WriteLine("\n¡Venta registrada con éxito!");
    Console.WriteLine("Presione cualquier tecla para regresar.");
    Console.ReadKey();
}
