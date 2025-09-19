using ProductosList.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProductosList.Repositoies
{
    public interface IProductoRepository
    {
        IEnumerable<Producto> GetAllProductos();
    }
}
