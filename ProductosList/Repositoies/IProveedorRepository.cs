using ProductosList.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProductosList.Repositoies
{
    public interface IProveedorRepository
    {
        IEnumerable<Proveedor> GetProveedoresByNombreContactoAndCiudad(string nombreContacto, string ciudad);
    }
}
