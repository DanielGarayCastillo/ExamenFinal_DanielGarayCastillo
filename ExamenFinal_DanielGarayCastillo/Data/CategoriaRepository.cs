using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using ProyectoRaiz.Models;

namespace ProyectoRaiz.Data
{
    public class CategoriaRepository
    {
        private const string SpInsert = "sp_Categoria_Insert";
        private const string SpUpdate = "sp_Categoria_Update";
        private const string SpDelete = "sp_Categoria_Delete";
        private const string SpGetAll = "sp_Categoria_GetAll";
        private const string SpGetById = "sp_Categoria_GetById";
        private const string SpSearch = "sp_Categoria_Search";
        private const string SpGetCount = "sp_Categoria_GetCount";

        public int Create(Categoria categoria)
        {
            var parameters = new SqlParameter[]
            {
                new SqlParameter("@Nombre", categoria.Nombre ?? (object)DBNull.Value),
                new SqlParameter("@Descripcion", categoria.Descripcion ?? (object)DBNull.Value)
            };

            object result = DbHelper.ExecuteScalar(SpInsert, CommandType.StoredProcedure, parameters);
            return Convert.ToInt32(result);
        }

        public bool Update(Categoria categoria)
        {
            var parameters = new SqlParameter[]
            {
                new SqlParameter("@Id", categoria.Id),
                new SqlParameter("@Nombre", categoria.Nombre ?? (object)DBNull.Value),
                new SqlParameter("@Descripcion", categoria.Descripcion ?? (object)DBNull.Value)
            };

            int rowsAffected = DbHelper.ExecuteNonQuery(SpUpdate, CommandType.StoredProcedure, parameters);
            return rowsAffected > 0;
        }

        public bool Delete(int id)
        {
            var parameters = new SqlParameter[]
            {
                new SqlParameter("@Id", id)
            };

            int rowsAffected = DbHelper.ExecuteNonQuery(SpDelete, CommandType.StoredProcedure, parameters);
            return rowsAffected > 0;
        }

        public Categoria GetById(int id)
        {
            var parameters = new SqlParameter[]
            {
                new SqlParameter("@Id", id)
            };

            using (SqlDataReader reader = (SqlDataReader)DbHelper.ExecuteReader(SpGetById, CommandType.StoredProcedure, parameters))
            {
                if (reader.Read())
                {
                    var categoria = MapToCategoria(reader);
                    reader.Close();
                    return categoria;
                }
                reader.Close();
            }

            return null;
        }

        public List<Categoria> GetAll()
        {
            var categorias = new List<Categoria>();

            using (SqlDataReader reader = (SqlDataReader)DbHelper.ExecuteReader(SpGetAll, CommandType.StoredProcedure))
            {
                while (reader.Read())
                {
                    categorias.Add(MapToCategoria(reader));
                }
                reader.Close();
            }

            return categorias;
        }

        public List<Categoria> Search(string searchTerm)
        {
            var categorias = new List<Categoria>();
            var parameters = new SqlParameter[]
            {
                new SqlParameter("@SearchTerm", searchTerm ?? (object)DBNull.Value)
            };

            using (SqlDataReader reader = (SqlDataReader)DbHelper.ExecuteReader(SpSearch, CommandType.StoredProcedure, parameters))
            {
                while (reader.Read())
                {
                    categorias.Add(MapToCategoria(reader));
                }
                reader.Close();
            }

            return categorias;
        }

        public int GetCount()
        {
            object result = DbHelper.ExecuteScalar(SpGetCount, CommandType.StoredProcedure);
            return Convert.ToInt32(result);
        }

        private Categoria MapToCategoria(SqlDataReader reader)
        {
            var categoria = new Categoria();

            if (reader["Id"] != DBNull.Value)
                categoria.Id = Convert.ToInt32(reader["Id"]);

            if (reader["Nombre"] != DBNull.Value)
                categoria.Nombre = reader["Nombre"].ToString();

            if (reader["Descripcion"] != DBNull.Value)
                categoria.Descripcion = reader["Descripcion"].ToString();

            if (reader["FechaCreacion"] != DBNull.Value)
                categoria.FechaCreacion = Convert.ToDateTime(reader["FechaCreacion"]);

            if (reader["FechaActualizacion"] != DBNull.Value)
                categoria.FechaActualizacion = Convert.ToDateTime(reader["FechaActualizacion"]);

            return categoria;
        }
    }
}