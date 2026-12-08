using Dapper;
using EmpaqueRosasApp.Models;
using Microsoft.Data.Sqlite;

namespace EmpaqueRosasApp.Data
{
    public class Cajas
    {
        private SqliteConnection SqliteConnection;

        public Cajas(string nombreBdd)
        {
            string rutaBdd = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), nombreBdd);

            SqliteConnection = new SqliteConnection($"Data Source={rutaBdd}");
            SqliteConnection.Open();

            string sql = @"CREATE TABLE IF NOT EXISTS Cajas (
                            Id INTEGER PRIMARY KEY AUTOINCREMENT,
                            Cliente TEXT NOT NULL,
                            TipoCaja TEXT NOT NULL,
                            CodigoEtiqueta TEXT NOT NULL,
                            Estado TEXT NOT NULL,
                            FechaCierre TEXT,
                            MotivoReapertura TEXT
                        );";
            SqliteConnection.Execute(sql);
        }

        public Caja Insertar(Caja caja)
        {
            string sql = @"INSERT INTO Cajas (Cliente, TipoCaja, CodigoEtiqueta, Estado, FechaCierre, MotivoReapertura)
                           VALUES (@Cliente, @TipoCaja, @CodigoEtiqueta, @Estado, @FechaCierre, @MotivoReapertura);
                           SELECT last_insert_rowid();";

            int nuevoId = SqliteConnection.ExecuteScalar<int>(sql, caja);
            caja.Id = nuevoId;
            return caja;
        }

        public List<Caja> Leer()
        {
            string sql = "SELECT * FROM Cajas ORDER BY Id DESC;";
            return SqliteConnection.Query<Caja>(sql).AsList();
        }

        public Caja LeerPorId(int id)
        {
            string sql = "SELECT * FROM Cajas WHERE Id = @Id;";
            return SqliteConnection.QueryFirstOrDefault<Caja>(sql, new { Id = id });
        }

        public Caja LeerPorCodigo(string codigo)
        {
            string sql = "SELECT * FROM Cajas WHERE lower(CodigoEtiqueta) = lower(@Codigo);";
            return SqliteConnection.QueryFirstOrDefault<Caja>(sql, new { Codigo = codigo });
        }

        public bool Actualizar(Caja caja)
        {
            string sql = @"UPDATE Cajas
                           SET Cliente = @Cliente,
                               TipoCaja = @TipoCaja,
                               CodigoEtiqueta = @CodigoEtiqueta,
                               Estado = @Estado,
                               FechaCierre = @FechaCierre,
                               MotivoReapertura = @MotivoReapertura
                           WHERE Id = @Id;";
            return SqliteConnection.Execute(sql, caja) > 0;
        }

        public bool Eliminar(int id)
        {
            string sql = "DELETE FROM Cajas WHERE Id = @Id;";
            return SqliteConnection.Execute(sql, new { Id = id }) > 0;
        }
    }
}
