using System.Collections.Generic;
using MercaditoUTM.src.core.Entities;

namespace MercaditoUTM.src.Application
{
    public interface IConsultarProductos
    {
        List<Articulo> Ejecutar();
    }
}