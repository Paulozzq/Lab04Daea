using ProductosList.Entities;
using ProductosList.Repositoies;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProductosList.Services
{
    public class ProveedorService
    {
        private readonly IProveedorRepository _proveedorRepository;

        public ProveedorService(IProveedorRepository proveedorRepository)
        {
            _proveedorRepository = proveedorRepository;
        }

        public IEnumerable<Proveedor> GetProveedoresByNombreContactoAndCiudad(string nombreContacto, string ciudad)
        {
            // Aquí podrías meter validaciones de negocio si quieres
            return _proveedorRepository.GetProveedoresByNombreContactoAndCiudad(nombreContacto, ciudad);
        }
    }
}
