using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Web;

namespace ProyectoRaiz
{
    public static class DatabaseInitializer
    {
        private static readonly string MasterConnectionString = ConfigurationManager.ConnectionStrings["DefaultConnection"].ConnectionString;
        private static string DatabaseConnectionString => GetDatabaseConnectionString();

        public static void InitializeDatabase()
        {
            try
            {
                // Crear base de datos si no existe
                CreateDatabase();

                // Crear tablas si no existen
                CreateTables();

                // Crear stored procedures si no existen
                CreateStoredProcedures();

                // Insertar datos de ejemplo si no existen
                InsertSampleData();
            }
            catch (Exception ex)
            {
                // Registrar error pero no detener la aplicación
                HttpContext.Current.Trace.Write("DatabaseInitializer", "Error", ex.Message);
            }
        }

        private static void CreateDatabase()
        {
            using (var connection = new SqlConnection(MasterConnectionString))
            {
                connection.Open();

                // Verificar si la base de datos existe
                string checkDbQuery = "SELECT database_id FROM sys.databases WHERE Name = 'PlantasDB'";
                using (var command = new SqlCommand(checkDbQuery, connection))
                {
                    var result = command.ExecuteScalar();
                    if (result != null) return; // La base de datos ya existe
                }

                // Crear la base de datos
                string createDbQuery = "CREATE DATABASE [PlantasDB]";
                using (var command = new SqlCommand(createDbQuery, connection))
                {
                    command.ExecuteNonQuery();
                }
            }
        }

        private static void CreateTables()
        {
            using (var connection = new SqlConnection(DatabaseConnectionString))
            {
                connection.Open();

                // Crear tabla Categorias si no existe
                if (!TableExists(connection, "Categorias"))
                {
                    string createCategoriasTable = @"
                    CREATE TABLE [dbo].[Categorias] (
                        [Id] INT PRIMARY KEY IDENTITY(1,1),
                        [Nombre] NVARCHAR(100) NOT NULL,
                        [Descripcion] NVARCHAR(500) NULL,
                        [FechaCreacion] DATETIME DEFAULT GETDATE(),
                        [FechaActualizacion] DATETIME DEFAULT GETDATE()
                    )";
                    ExecuteNonQuery(connection, createCategoriasTable);
                }

                // Crear tabla Plantas si no existe
                if (!TableExists(connection, "Plantas"))
                {
                    string createPlantasTable = @"
                    CREATE TABLE [dbo].[Plantas] (
                        [Id] INT PRIMARY KEY IDENTITY(1,1),
                        [Nombre] NVARCHAR(100) NOT NULL,
                        [NombreCientifico] NVARCHAR(150) NULL,
                        [Descripcion] NVARCHAR(500) NULL,
                        [CategoriaId] INT NOT NULL,
                        [Precio] DECIMAL(18, 2) NOT NULL,
                        [Stock] INT NOT NULL DEFAULT 0,
                        [Imagen] NVARCHAR(255) NULL,
                        [FechaCreacion] DATETIME DEFAULT GETDATE(),
                        [FechaActualizacion] DATETIME DEFAULT GETDATE(),
                        CONSTRAINT [FK_Plantas_Categorias] FOREIGN KEY ([CategoriaId]) REFERENCES [dbo].[Categorias]([Id])
                    )";
                    ExecuteNonQuery(connection, createPlantasTable);

                    // Crear índices
                    ExecuteNonQuery(connection, "CREATE INDEX [IX_Categorias_Nombre] ON [dbo].[Categorias]([Nombre])");
                    ExecuteNonQuery(connection, "CREATE INDEX [IX_Plantas_Nombre] ON [dbo].[Plantas]([Nombre])");
                    ExecuteNonQuery(connection, "CREATE INDEX [IX_Plantas_CategoriaId] ON [dbo].[Plantas]([CategoriaId])");
                }
            }
        }

        private static void CreateStoredProcedures()
        {
            using (var connection = new SqlConnection(DatabaseConnectionString))
            {
                connection.Open();

                // Stored procedures para Categorías
                if (!StoredProcedureExists(connection, "sp_Categoria_Insert"))
                {
                    string sp = @"
                    CREATE PROCEDURE [dbo].[sp_Categoria_Insert]
                        @Nombre NVARCHAR(100),
                        @Descripcion NVARCHAR(500) = NULL
                    AS
                    BEGIN
                        SET NOCOUNT ON;
                        INSERT INTO [dbo].[Categorias] (Nombre, Descripcion, FechaActualizacion)
                        VALUES (@Nombre, @Descripcion, GETDATE());
                        SELECT SCOPE_IDENTITY() AS NewId;
                    END";
                    ExecuteNonQuery(connection, sp);
                }

                if (!StoredProcedureExists(connection, "sp_Categoria_GetAll"))
                {
                    string sp = @"
                    CREATE PROCEDURE [dbo].[sp_Categoria_GetAll]
                    AS
                    BEGIN
                        SET NOCOUNT ON;
                        SELECT Id, Nombre, Descripcion, FechaCreacion, FechaActualizacion
                        FROM [dbo].[Categorias]
                        ORDER BY Nombre;
                    END";
                    ExecuteNonQuery(connection, sp);
                }

                // Stored procedures para Plantas
                if (!StoredProcedureExists(connection, "sp_Planta_GetAll"))
                {
                    string sp = @"
                    CREATE PROCEDURE [dbo].[sp_Planta_GetAll]
                    AS
                    BEGIN
                        SET NOCOUNT ON;
                        SELECT 
                            p.Id, p.Nombre, p.NombreCientifico, p.Descripcion, 
                            p.CategoriaId, c.Nombre AS CategoriaNombre, 
                            p.Precio, p.Stock, p.Imagen, 
                            p.FechaCreacion, p.FechaActualizacion
                        FROM [dbo].[Plantas] p
                        INNER JOIN [dbo].[Categorias] c ON p.CategoriaId = c.Id
                        ORDER BY p.Nombre;
                    END";
                    ExecuteNonQuery(connection, sp);
                }

                if (!StoredProcedureExists(connection, "sp_ReportePlantasPorCategoria"))
                {
                    string sp = @"
                    CREATE PROCEDURE [dbo].[sp_ReportePlantasPorCategoria]
                    AS
                    BEGIN
                        SET NOCOUNT ON;
                        SELECT 
                            c.Id AS CategoriaId,
                            c.Nombre AS NombreCategoria,
                            COUNT(p.Id) AS CantidadPlantas
                        FROM [dbo].[Categorias] c
                        LEFT JOIN [dbo].[Plantas] p ON c.Id = p.CategoriaId
                        GROUP BY c.Id, c.Nombre
                        ORDER BY c.Nombre;
                    END";
                    ExecuteNonQuery(connection, sp);
                }
            }
        }

        private static void InsertSampleData()
        {
            using (var connection = new SqlConnection(DatabaseConnectionString))
            {
                connection.Open();

                // Verificar si ya hay datos
                using (var command = new SqlCommand("SELECT COUNT(*) FROM Categorias", connection))
                {
                    int count = Convert.ToInt32(command.ExecuteScalar());
                    if (count > 0) return; // Ya hay datos
                }

                // Insertar categorías
                string insertCategorias = @"
                INSERT INTO [dbo].[Categorias] (Nombre, Descripcion) VALUES 
                ('Plantas de Interior', 'Plantas adecuadas para espacios interiores'),
                ('Plantas de Exterior', 'Plantas para jardines y espacios exteriores'),
                ('Suculentas', 'Plantas con capacidad de almacenar agua'),
                ('Plantas Medicinales', 'Plantas con propiedades medicinales'),
                ('Plantas Ornamentales', 'Plantas valoradas por su belleza estética'),
                ('Árboles', 'Plantas leñosas de gran tamaño'),
                ('Flores', 'Plantas cultivadas por sus flores'),
                ('Hierbas Aromáticas', 'Plantas con aromas intensos')";
                ExecuteNonQuery(connection, insertCategorias);

                // Insertar plantas
                string insertPlantas = @"
                INSERT INTO [dbo].[Plantas] (Nombre, NombreCientifico, Descripcion, CategoriaId, Precio, Stock) VALUES 
                ('Monstera Deliciosa', 'Monstera deliciosa', 'Planta tropical popular por sus hojas grandes y perforadas', 1, 25.00, 25),
                ('Pothos', 'Epipremnum aureum', 'Planta colgante fácil de cuidar, ideal para interiores', 1, 40.00, 40),
                ('Rosa', 'Rosa spp.', 'Flor clásica de jardín, disponible en muchos colores', 2, 60.00, 60),
                ('Lavanda', 'Lavandula angustifolia', 'Planta aromática con propiedades relajantes', 7, 30.00, 30),
                ('Aloe Vera', 'Aloe barbadensis miller', 'Suculenta con propiedades medicinales para la piel', 3, 45.00, 45),
                ('Roble', 'Quercus robur', 'Árbol de hoja caduca, símbolo de fuerza', 6, 15.00, 15),
                ('Orquídea', 'Orchidaceae', 'Flor exótica y elegante', 5, 20.00, 20),
                ('Manzanilla', 'Matricaria chamomilla', 'Hierba medicinal con flores blancas', 7, 50.00, 50),
                ('Cactus de Navidad', 'Schlumbergera', 'Cactus que florece en invierno', 3, 35.00, 35),
                ('Helecho', 'Polypodiopsida', 'Planta de sombra con hojas frondosas', 1, 55.00, 55)";
                ExecuteNonQuery(connection, insertPlantas);
            }
        }

        private static bool TableExists(SqlConnection connection, string tableName)
        {
            using (var command = new SqlCommand(
                "SELECT COUNT(*) FROM INFORMATION_SCHEMA.TABLES WHERE TABLE_SCHEMA = 'dbo' AND TABLE_NAME = @tableName",
                connection))
            {
                command.Parameters.AddWithValue("@tableName", tableName);
                int count = Convert.ToInt32(command.ExecuteScalar());
                return count > 0;
            }
        }

        private static bool StoredProcedureExists(SqlConnection connection, procedureName)
        {
            using (var command = new SqlCommand(
                "SELECT COUNT(*) FROM INFORMATION_SCHEMA.ROUTINES WHERE ROUTINE_SCHEMA = 'dbo' AND ROUTINE_NAME = @procedureName",
                connection))
            {
                command.Parameters.AddWithValue("@procedureName", procedureName);
                int count = Convert.ToInt32(command.ExecuteScalar());
                return count > 0;
            }
        }

        private static void ExecuteNonQuery(SqlConnection connection, string commandText)
        {
            using (var command = new SqlCommand(commandText, connection))
            {
                command.ExecuteNonQuery();
            }
        }

        private static string GetDatabaseConnectionString()
        {
            var builder = new SqlConnectionStringBuilder(MasterConnectionString);
            builder.InitialCatalog = "PlantasDB";
            return builder.ConnectionString;
        }
    }
}