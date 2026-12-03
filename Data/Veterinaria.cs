using System;
using System.IO;
using System.Collections.Generic;
using Dapper;
using Microsoft.Data.Sqlite;
using RamirezPabloVeterinariaMAUI.Clase;

namespace RamirezPabloVeterinariaMAUI.Data
{
    public class Veterinaria
    {
        private SqliteConnection conexion;

        public Veterinaria(string nombreBdd)
        {
            string ruta = Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                nombreBdd);

            string cadenaConexion = $"Data Source={ruta}";
            conexion = new SqliteConnection(cadenaConexion);
            conexion.Open();
            conexion.Execute("PRAGMA foreign_keys = ON;");
        }

        public void CrearTablas()
        {
            string sqlDuenos = @"CREATE TABLE IF NOT EXISTS Duenos (
                Id INTEGER PRIMARY KEY AUTOINCREMENT,
                Nombre TEXT NOT NULL,
                Telefono TEXT NOT NULL,
                Direccion TEXT NOT NULL
            );";
            conexion.Execute(sqlDuenos);

            string sqlMascotas = @"CREATE TABLE IF NOT EXISTS Mascotas (
                Id INTEGER PRIMARY KEY AUTOINCREMENT,
                Nombre TEXT NOT NULL,
                Especie TEXT NOT NULL,
                Edad INTEGER NOT NULL,
                DuenoId INTEGER NOT NULL,
                FOREIGN KEY (DuenoId) REFERENCES Duenos(Id)
            );";
            conexion.Execute(sqlMascotas);
        }

        public Dueno InsertarDueno(Dueno dueno)
        {
            string sql = @"INSERT INTO Duenos (Nombre, Telefono, Direccion)
                           VALUES (@Nombre, @Telefono, @Direccion);
                           SELECT last_insert_rowid();";

            dueno.Id = conexion.ExecuteScalar<int>(sql, dueno);
            return dueno;
        }

        public List<Dueno> LeerDuenos()
        {
            string sql = @"SELECT * FROM Duenos ORDER BY Nombre;";
            return conexion.Query<Dueno>(sql).AsList();
        }

        public Dueno? LeerDuenoPorId(int id)
        {
            string sql = @"SELECT * FROM Duenos WHERE Id = @Id;";
            return conexion.QueryFirstOrDefault<Dueno>(sql, new { Id = id });
        }

        public bool ActualizarDueno(Dueno dueno)
        {
            string sql = @"UPDATE Duenos
                           SET Nombre = @Nombre,
                               Telefono = @Telefono,
                               Direccion = @Direccion
                           WHERE Id = @Id;";

            return conexion.Execute(sql, dueno) > 0;
        }

        public bool EliminarDueno(int id)
        {
            using var transaccion = conexion.BeginTransaction();

            string sqlMascotas = @"DELETE FROM Mascotas WHERE DuenoId = @DuenoId;";
            conexion.Execute(sqlMascotas, new { DuenoId = id }, transaccion);

            string sqlDueno = @"DELETE FROM Duenos WHERE Id = @Id;";
            int eliminados = conexion.Execute(sqlDueno, new { Id = id }, transaccion);

            transaccion.Commit();
            return eliminados > 0;
        }

        public Mascota InsertarMascota(Mascota mascota)
        {
            string sql = @"INSERT INTO Mascotas (Nombre, Especie, Edad, DuenoId)
                           VALUES (@Nombre, @Especie, @Edad, @DuenoId);
                           SELECT last_insert_rowid();";

            mascota.Id = conexion.ExecuteScalar<int>(sql, mascota);
            return mascota;
        }

        public List<Mascota> LeerMascotas()
        {
            string sql = @"SELECT * FROM Mascotas ORDER BY Nombre;";
            return conexion.Query<Mascota>(sql, new { }).AsList();
        }

        public Mascota? LeerMascotaPorId(int id)
        {
            string sql = @"SELECT * FROM Mascotas WHERE Id = @Id;";
            return conexion.QueryFirstOrDefault<Mascota>(sql, new { Id = id });
        }

        public List<Mascota> LeerMascotasPorDueno(int duenoId)
        {
            string sql = @"SELECT * FROM Mascotas WHERE DuenoId = @DuenoId ORDER BY Nombre;";
            return conexion.Query<Mascota>(sql, new { DuenoId = duenoId }).AsList();
        }

        public bool ActualizarMascota(Mascota mascota)
        {
            string sql = @"UPDATE Mascotas
                           SET Nombre = @Nombre,
                               Especie = @Especie,
                               Edad = @Edad,
                               DuenoId = @DuenoId
                           WHERE Id = @Id;";

            return conexion.Execute(sql, mascota) > 0;
        }

        public bool EliminarMascota(int id)
        {
            string sql = @"DELETE FROM Mascotas WHERE Id = @Id;";
            return conexion.Execute(sql, new { Id = id }) > 0;
        }
    }
}
