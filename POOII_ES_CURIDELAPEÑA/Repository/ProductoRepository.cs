using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.Data.SqlClient;
using POOII_ES_CURIDELAPEÑA.Models;
using System.Collections.Generic;
using System.Data;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace POOII_ES_CURIDELAPEÑA.Repository
{
    public class ProductoRepository
    {
        private readonly string _connectionString;

        public ProductoRepository(string connectionString)
        {
            _connectionString = connectionString ?? throw new ArgumentNullException(nameof(connectionString));
        }

        public async Task<(List<Producto> Items, int totalRegistros)> ListarProductosPaginadosAsync(
            int page = 1,
            int pageSize = 6
        )
        {
            var lista = new List<Producto>();
            int totalRegistros = 0;

            using (var conn = new SqlConnection(_connectionString))
            using (var cmd = new SqlCommand("dbo.sp_ListarProductosPaginado", conn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@page", page);
                cmd.Parameters.AddWithValue("@pageSize", pageSize);

                await conn.OpenAsync();
                using (var reader = await cmd.ExecuteReaderAsync())
                {
                    while (await reader.ReadAsync())
                    {
                        if (totalRegistros == 0 && !reader.IsDBNull(reader.GetOrdinal("TotalRegistros")))
                        {
                            totalRegistros = Convert.ToInt32(reader["TotalRegistros"]);
                        }

                        var producto = new Producto()
                        {
                            IdProducto = Convert.ToInt32(reader["IdProducto"]),
                            Nombre = reader["Nombre"].ToString(),
                            Precio = Convert.ToDecimal(reader["Precio"]),
                            Stock = Convert.ToInt32(reader["Stock"]),
                            IdCategoria = Convert.ToInt32(reader["IdCategoria"]),
                            NombreCategoria = reader["NombreCategoria"].ToString()

                        };
                        lista.Add(producto);
                    }
                }
            }
            return (lista, totalRegistros);
        }
        public async Task<(string Resultado, string Mensaje)> AgregarProductoAsync(Producto producto)
        {
            using (var conn = new SqlConnection(_connectionString))
            using (var cmd = new SqlCommand("dbo.sp_AgregarProducto", conn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@nombre", producto.Nombre);
                cmd.Parameters.AddWithValue("@precio", producto.Precio);
                cmd.Parameters.AddWithValue("@stock", producto.Stock);
                cmd.Parameters.AddWithValue("@idcategoria", producto.IdCategoria);

                await conn.OpenAsync();
                using (var reader = await cmd.ExecuteReaderAsync())
                {
                    if (await reader.ReadAsync())
                    {
                        return (reader["resultado"].ToString(), reader["mensaje"].ToString());
                    }
                }
            }
            return ("ERROR", "No se pudo procesar la peticion");
        }

        public async Task<Producto> ObtenerProductoPorIdAsync(int idProducto)
        {
            using (var conn = new SqlConnection(_connectionString))
            using (var cmd = new SqlCommand("dbo.sp_ObtenerProductoPorId", conn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@idproducto", idProducto);

                await conn.OpenAsync();
                using (var reader = await cmd.ExecuteReaderAsync())
                {
                    if (await reader.ReadAsync())
                    {
                        return new Producto
                        {
                            IdProducto = Convert.ToInt32(reader["IdProducto"]),
                            Nombre = reader["Nombre"].ToString(),
                            Precio = Convert.ToDecimal(reader["Precio"]),
                            Stock = Convert.ToInt32(reader["Stock"]),
                            IdCategoria = Convert.ToInt32(reader["IdCategoria"]),
                            NombreCategoria = reader["NombreCategoria"].ToString()
                        };
                    }
                }
                return null;
            }
        }

        public async Task<(string Resultado, string Mensaje)> ActualizarProductoAsync(Producto producto)
        {
            using (var conn = new SqlConnection(_connectionString))
            using (var cmd = new SqlCommand("dbo.sp_ActualizarProducto", conn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@idproducto", producto.IdProducto);
                cmd.Parameters.AddWithValue("@nombre", producto.Nombre);
                cmd.Parameters.AddWithValue("@precio", producto.Precio);
                cmd.Parameters.AddWithValue("@stock", producto.Stock);
                cmd.Parameters.AddWithValue("@idcategoria", producto.IdCategoria);

                await conn.OpenAsync();
                using (var reader = await cmd.ExecuteReaderAsync())
                {
                    if (await reader.ReadAsync())
                    {
                        return (reader["resultado"].ToString(), reader["mensaje"].ToString());
                    }
                }
            }
            return ("ERROR", "No se pudo procesar la actualización");
        }

        public async Task<(string Resultado, string Mensaje)> EliminarProductoAsync(int id)
        {
            using (var conn = new SqlConnection(_connectionString))
            using (var cmd = new SqlCommand("dbo.sp_EliminarProducto", conn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@idproducto", id);

                await conn.OpenAsync();
                using (var reader = await cmd.ExecuteReaderAsync())
                {
                    if (await reader.ReadAsync())
                    {
                        return (reader["resultado"].ToString(), reader["mensaje"].ToString());
                    }
                }
            }
            return ("ERROR", "No se pudo procesar la solicitud");
        }
        public async Task<List<Categoria>> ListarCategoriasAsync()
        {
            var lista = new List<Categoria>();

            using (var conn = new SqlConnection(_connectionString))
            using (var cmd = new SqlCommand("dbo.sp_ListarCategorias", conn))
            {
                cmd.CommandType = CommandType.StoredProcedure;

                await conn.OpenAsync();
                using (var reader = await cmd.ExecuteReaderAsync())
                {
                    while (await reader.ReadAsync())
                    {
                        var categoria = new Categoria
                        {
                            IdCategoria = Convert.ToInt32(reader["IdCategoria"]),
                            Nombre = reader["Nombre"].ToString(),
                            Descripcion = reader["Descripcion"].ToString()
                        };
                        lista.Add(categoria);
                    }
                }
            }
            return lista;
        }







    }
}
