using Dapper;
using EmpaqueRosasApp.Models;
using Microsoft.Data.Sqlite;

namespace EmpaqueRosasApp.Data
{
    public class Variedades
    {
        private SqliteConnection SqliteConnection;

        public Variedades(string nombreBdd)
        {
            string rutaBdd = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), nombreBdd);

            SqliteConnection = new SqliteConnection($"Data Source={rutaBdd}");
            SqliteConnection.Open();

            string sql = @"CREATE TABLE IF NOT EXISTS Variedades (
                            Id INTEGER PRIMARY KEY AUTOINCREMENT,
                            Nombre TEXT NOT NULL,
                            Color TEXT NOT NULL,
                            LongitudMinCm INTEGER NOT NULL,
                            LongitudMaxCm INTEGER NOT NULL
                        );";
            SqliteConnection.Execute(sql);
        }

        public Variedad Insertar(Variedad variedad)
        {
            string sql = @"INSERT INTO Variedades (Nombre, Color, LongitudMinCm, LongitudMaxCm)
                           VALUES (@Nombre, @Color, @LongitudMinCm, @LongitudMaxCm);
                           SELECT last_insert_rowid();";

            int nuevoId = SqliteConnection.ExecuteScalar<int>(sql, variedad);
            variedad.Id = nuevoId;
            return variedad;
        }

        public List<Variedad> Leer()
        {
            string sql = "SELECT * FROM Variedades ORDER BY Nombre;";
            return SqliteConnection.Query<Variedad>(sql).AsList();
        }

        public Variedad LeerPorId(int id)
        {
            string sql = "SELECT * FROM Variedades WHERE Id = @Id;";
            return SqliteConnection.QueryFirstOrDefault<Variedad>(sql, new { Id = id });
        }
    }
}
