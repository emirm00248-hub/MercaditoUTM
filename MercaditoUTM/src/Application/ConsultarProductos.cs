using System.Collections.Generic;
using MercaditoUTM.src.core.Entities;

namespace MercaditoUTM.src.Application
{
    public class ConsultarProductos : IConsultarProductos
    {
        // Shared static list for in-memory storage of products
        internal static List<Articulo> _productos = new List<Articulo>();

        public List<Articulo> Ejecutar()
        {
            return _productos;
        }

        // Method to initialize with some dummy data if the list is empty (for demonstration)
        public static void InitializeWithDummyData()
        {
            if (_productos.Count == 0)
            {
                _productos.Add(new Articulo
                {
                    Nombre = "Laptop Gamer",
                    Descripcion = "Laptop de alto rendimiento para juegos.",
                    Marca = "MSI",
                    Modelo = "Titan GT77",
                    SKU = "MSI-TGT77-001",
                    Precio = 2500.00m,
                    Stock = 10
                });
                _productos.Add(new Articulo
                {
                    Nombre = "Teclado Mecánico",
                    Descripcion = "Teclado RGB con switches Cherry MX.",
                    Marca = "Corsair",
                    Modelo = "K70 RGB",
                    SKU = "COR-K70RGB-002",
                    Precio = 150.00m,
                    Stock = 50
                });
                _productos.Add(new Articulo
                {
                    Nombre = "Mouse Inalámbrico",
                    Descripcion = "Mouse ergonómico con sensor de alta precisión.",
                    Marca = "Logitech",
                    Modelo = "MX Master 3S",
                    SKU = "LOG-MXM3S-003",
                    Precio = 99.99m,
                    Stock = 30
                });
            }
        }
    }
}