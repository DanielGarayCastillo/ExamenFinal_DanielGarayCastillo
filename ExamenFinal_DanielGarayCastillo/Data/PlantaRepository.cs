using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using ProyectoRaiz.Models;

namespace ProyectoRaiz.Data
{
    public class PlantaRepository
    {
        private const string SpInsert = "sp_Planta_Insert";
        private const string SpUpdate = "sp_Planta_Update";
        private const string SpDelete = "sp_Planta_Delete";
        private const string SpGetAll = "sp_Planta_GetAll";
        private const string SpGetById = "sp_Planta_GetById";
        private const string SpGetByCategoria = "sp_Planta_GetByCategoria";
        private const string SpSearch = "sp_Planta_Search";

        public int Create(Planta planta)
        {
            var parameters = new SqlParameter[]
            {
                new SqlParameter("@Nombre", planta.Nombre ?? (object)DBNull.Value),
                new SqlParameter("@NombreCientifico", planta.NombreCientifico ?? (object)DBNull.Value),
                new SqlParameter("@Descripcion", planta.Descripcion ?? (object)DBNull.Value),
                new SqlParameter("@CategoriaId", planta.CategoriaId),
                new SqlParameter("@Precio", planta.Precio),
                new SqlParameter("@Stock", planta.Stock),
                new SqlParameter("@Imagen", planta.Imagen ?? (object)DBNull.Value)
            };

            object result = DbHelper.ExecuteScalar(SpInsert, CommandType.StoredProcedure, parameters);
            return Convert.ToInt32(result);
        }

        public bool Update(Planta planta)
        {
            var parameters = new SqlParameter[]
            {
                new SqlParameter("@Id", planta.Id),
                new SqlParameter("@Nombre", planta.Nombre ?? (object)DBNull.Value),
                new SqlParameter("@NombreCientifico", planta.NombreCientifico ?? (object)DBNull.Value),
                new SqlParameter("@Descripcion", planta.Descripcion ?? (object)DBNull.Value),
                new SqlParameter("@CategoriaId", planta.CategoriaId),
                new SqlParameter("@Precio", planta.Precio),
                new SqlParameter("@Stock", planta.Stock),
                new SqlParameter("@Imagen", planta.Imagen ?? (object)DBNull.Value)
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

        public Planta GetById(int id)
        {
            var parameters = new SqlParameter[]
            {
                new SqlParameter("@Id", id)
            };

            using (SqlDataReader reader = (SqlDataReader)DbHelper.ExecuteReader(SpGetById, CommandType.StoredProcedure, parameters))
            {
                if (reader.Read())
                {
                    var planta = MapToPlanta(reader);
                    reader.Close();
                    return planta;
                }
                reader.Close();
            }

            return null;
        }

        public List<Planta> GetAll()
        {
            var plantas = new List<Planta>();

            using (SqlDataReader reader = (SqlDataReader)DbHelper.ExecuteReader(SpGetAll, CommandType.StoredProcedure))
            {
                while (reader.Read())
                {
                    plantas.Add(MapToPlanta(reader));
                }
                reader.Close();
            }

            return plantas;
        }

        public List<Planta> GetByCategoria(int categoriaId)
        {
            var plantas = new List<Planta>();
            var parameters = new SqlParameter[]
            {
                new SqlParameter("@CategoriaId", categoriaId)
            };

            using (SqlDataReader reader = (SqlDataReader)DbHelper.ExecuteReader(SpGetByCategoria, CommandType.StoredProcedure, parameters))
            {
                while (reader.Read())
                {
                    plantas.Add(MapToPlanta(reader));
                }
                reader.Close();
            }

            return plantas;
        }

        public List<Planta> Search(string searchTerm)
        {
            var plantas = new List<Planta>();
            var parameters = new SqlParameter[]
            {
                new SqlParameter("@SearchTerm", searchTerm ?? (object)DBNull.Value)
            };

            using (SqlDataReader reader = (SqlDataReader)DbHelper.ExecuteReader(SpSearch, CommandType.StoredProcedure, parameters))
            {
                while (reader.Read())
                {
                    plantas.Add(MapToPlanta(reader));
                }
                reader.Close();
            }

            return plantas;
        }

        private Planta MapToPlanta(SqlDataReader reader)
        {
            var planta = new Planta();

            if (reader["Id"] != DBNull.Value)
                planta.Id = Convert.ToInt32(reader["Id"]);

            if (reader["Nombre"] != DBNull.Value)
                planta.Nombre = reader["Nombre"].ToString();

            if (reader["NombreCientifico"] != DBNull.Value)
                planta.NombreCientifico = reader["NombreCientifico"].ToString();

            if (reader["Descripcion"] != DBNull.Value)
                planta.Descripcion = reader["Descripcion"].ToString();

            if (reader["CategoriaId"] != DBNull.Value)
                planta.CategoriaId = Convert.ToInt32(reader["CategoriaId"]);

            if (reader["Precio"] != DBNull.Value)
                planta.Precio = Convert.ToDecimal(reader["Precio"]);

            if (reader["Stock"] != DBNull.Value)
                planta.Stock = Convert.ToInt32(reader["Stock"]);

            if (reader["Imagen"] != DBNull.Value)
                planta.Imagen = reader["Imagen"].ToString();

            if (reader["FechaCreacion"] != DBNull.Value)
                planta.FechaCreacion = Convert.ToDateTime(reader["FechaCreacion"]);

            if (reader["FechaActualizacion"] != DBNull.Value)
                planta.FechaActualizacion = Convert.ToDateTime(reader["FechaActualizacion"]);

            if (reader["CategoriaNombre"] != DBNull.Value)
                planta.CategoriaNombre = reader["CategoriaNombre"].ToString();

            return planta;
        }
    }
}