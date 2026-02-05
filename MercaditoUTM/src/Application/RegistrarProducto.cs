using MercaditoUTM.src.core.Entities;
using System.Collections.Generic;

namespace MercaditoUTM.src.Application
{
    public class RegistrarProducto : IRegistrarProducto
    {
        public void Ejecutar(Articulo producto)
        {
            // Add the new product to the shared static list from ConsultarProductos
            ConsultarProductos._productos.Add(producto);
        }
    }
}