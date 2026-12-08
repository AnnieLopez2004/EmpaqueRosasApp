using Dapper;
using EmpaqueRosasApp.Models;
using Microsoft.Data.Sqlite;

namespace EmpaqueRosasApp.Data
{
    public class Bonches
    {
        private SqliteConnection SqliteConnection;

        public Bonches(string nombreBdd)
        {
            string rutaBdd = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), nombreBdd);

            SqliteConnection = new SqliteConnection($"Data Source={rutaBdd}");
            SqliteConnection.Open();

            string sql = @"CREATE TABLE IF NOT EXISTS Bonches (
                            Id INTEGER PRIMARY KEY AUTOINCREMENT,
                            CajaId INTEGER NOT NULL,
                            VariedadId INTEGER NOT NULL,
                            Bloque TEXT NOT NULL,
                            Cosechador TEXT NOT NULL,
                            Tallos INTEGER NOT NULL,
                            LongitudCm INTEGER NOT NULL,
                            Rechazado INTEGER NOT NULL,
                            CausaRechazo TEXT,
                            FOREIGN KEY (CajaId) REFERENCES Cajas(Id),
                            FOREIGN KEY (VariedadId) REFERENCES Variedades(Id)
                        );";
            SqliteConnection.Execute(sql);
        }

        public Bonche Insertar(Bonche bonche)
        {
            string sql = @"INSERT INTO Bonches (CajaId, VariedadId, Bloque, Cosechador, Tallos, LongitudCm, Rechazado, CausaRechazo)
                           VALUES (@CajaId, @VariedadId, @Bloque, @Cosechador, @Tallos, @LongitudCm, @Rechazado, @CausaRechazo);
                           SELECT last_insert_rowid();";

            int nuevoId = SqliteConnection.ExecuteScalar<int>(sql, bonche);
            bonche.Id = nuevoId;
            return bonche;
        }

        public List<Bonche> LeerPorCaja(int cajaId)
        {
            string sql = @"SELECT b.*, v.Nombre AS VariedadNombre
                           FROM Bonches b
                           INNER JOIN Variedades v ON v.Id = b.VariedadId
                           WHERE b.CajaId = @CajaId
                           ORDER BY b.Id;";
            return SqliteConnection.Query<Bonche>(sql, new { CajaId = cajaId }).AsList();
        }

        public List<Bonche> LeerRechazados()
        {
            string sql = @"SELECT b.*, v.Nombre AS VariedadNombre, c.CodigoEtiqueta, c.Cliente
                           FROM Bonches b
                           INNER JOIN Variedades v ON v.Id = b.VariedadId
                           INNER JOIN Cajas c ON c.Id = b.CajaId
                           WHERE b.Rechazado = 1
                           ORDER BY b.Id DESC;";
            return SqliteConnection.Query<Bonche>(sql).AsList();
        }

        public bool Actualizar(Bonche bonche)
        {
            string sql = @"UPDATE Bonches
                           SET VariedadId = @VariedadId,
                               Bloque = @Bloque,
                               Cosechador = @Cosechador,
                               Tallos = @Tallos,
                               LongitudCm = @LongitudCm,
                               Rechazado = @Rechazado,
                               CausaRechazo = @CausaRechazo
                           WHERE Id = @Id;";
            return SqliteConnection.Execute(sql, bonche) > 0;
        }

        public bool Eliminar(int id)
        {
            string sql = "DELETE FROM Bonches WHERE Id = @Id;";
            return SqliteConnection.Execute(sql, new { Id = id }) > 0;
        }
    }
}
