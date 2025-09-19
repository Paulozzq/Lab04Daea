using ProductosList.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Data.SqlClient;
using ProductosList.Data;
using System.Data;

namespace ProductosList.Repositoies
{
    public class ProductoRepository : IProductoRepository
    {
        public IEnumerable<Producto> GetAllProductos()
        {
            var productos = new List<Producto>();

            using (var connection = DbConnectionFactory.CreateConnection())
            {
                using (var command = connection.CreateCommand())
                {
                    command.CommandText = "sp_GetAllProductos";
                    command.CommandType = CommandType.StoredProcedure;

                    connection.Open();
                    using (var reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            var producto = new Producto
                            {
                                IdProducto = reader.GetInt32(reader.GetOrdinal("IdProducto")),
                                NombreProducto = reader.GetString(reader.GetOrdinal("NombreProducto")),
                                IdProveedor = reader.GetInt32(reader.GetOrdinal("IdProveedor")),
                                IdCategoria = reader.GetInt32(reader.GetOrdinal("IdCategoria")),
                                CantidadPorUnidad = reader.GetString(reader.GetOrdinal("CantidadPorUnidad")),
                                PrecioUnidad = reader.GetDecimal(reader.GetOrdinal("PrecioUnidad")),
                                UnidadesEnExistencia = reader.GetInt16(reader.GetOrdinal("UnidadesEnExistencia")),
                                UnidadesEnPedido = reader.GetInt16(reader.GetOrdinal("UnidadesEnPedido")),
                                NivelNuevoPedido = reader.GetInt16(reader.GetOrdinal("NivelNuevoPedido")),
                                Suspendido = reader.GetInt16(reader.GetOrdinal("Suspendido"))
                            };

                            productos.Add(producto);
                        }
                    }
                }
            }

            return productos;
        }
    }
}
