using MercaditoUTM.src.Application;
using MercaditoUTM.src.core.Entities;

Console.WriteLine("Bienvenido a Mercadito UTM!");

// Initialize products with dummy data
ConsultarProductos.InitializeWithDummyData();

IConsultarProductos consultarProductos = new ConsultarProductos();
IRegistrarProducto registrarProducto = new RegistrarProducto();

Console.WriteLine("\n--- Productos Iniciales ---");
DisplayProducts(consultarProductos.Ejecutar());

Console.WriteLine("\n--- Registrando Nuevos Productos ---");

// Add 5 new products
registrarProducto.Ejecutar(new Articulo
{
    Nombre = "Smart TV 4K",
    Descripcion = "Televisor inteligente con resolución 4K.",
    Marca = "Samsung",
    Modelo = "QLED Q80T",
    SKU = "SAM-Q80T-004",
    Precio = 899.99m,
    Stock = 15
});

registrarProducto.Ejecutar(new Articulo
{
    Nombre = "Auriculares Inalámbricos",
    Descripcion = "Auriculares con cancelación de ruido y sonido premium.",
    Marca = "Sony",
    Modelo = "WH-1000XM5",
    SKU = "SON-XM5-005",
    Precio = 349.99m,
    Stock = 25
});

registrarProducto.Ejecutar(new Articulo
{
    Nombre = "Monitor Curvo Gaming",
    Descripcion = "Monitor de 27 pulgadas, 144Hz, 1ms respuesta.",
    Marca = "LG",
    Modelo = "UltraGear 27GN750",
    SKU = "LG-27GN750-006",
    Precio = 399.00m,
    Stock = 20
});

registrarProducto.Ejecutar(new Articulo
{
    Nombre = "Tarjeta Gráfica RTX",
    Descripcion = "Tarjeta de video de alto rendimiento para gaming y diseño.",
    Marca = "Nvidia",
    Modelo = "GeForce RTX 4080",
    SKU = "NVD-RTX4080-007",
    Precio = 1199.00m,
    Stock = 8
});

registrarProducto.Ejecutar(new Articulo
{
    Nombre = "Disco Duro SSD 1TB",
    Descripcion = "Unidad de estado sólido para almacenamiento rápido.",
    Marca = "Crucial",
    Modelo = "MX500",
    SKU = "CRU-MX500-008",
    Precio = 79.99m,
    Stock = 50
});

Console.WriteLine("5 nuevos productos registrados.");

Console.WriteLine("\n--- Todos los Productos (incluyendo los nuevos) ---");
DisplayProducts(consultarProductos.Ejecutar());

Console.WriteLine("\n¡Gracias por usar Mercadito UTM!");


static void DisplayProducts(List<Articulo> productos)
{
    if (productos.Count == 0)
    {
        Console.WriteLine("No hay productos para mostrar.");
        return;
    }

    foreach (var producto in productos)
    {
        Console.WriteLine($"------------------------------------");
        Console.WriteLine($"Nombre: {producto.Nombre}");
        Console.WriteLine($"Descripción: {producto.Descripcion}");
        Console.WriteLine($"Marca: {producto.Marca}");
        Console.WriteLine($"Modelo: {producto.Modelo}");
        Console.WriteLine($"SKU: {producto.SKU}");
        Console.WriteLine($"Precio: {producto.Precio:C}"); // Format as currency
        Console.WriteLine($"Stock: {producto.Stock}");
    }
}

