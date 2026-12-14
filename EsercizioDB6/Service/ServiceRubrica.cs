using EsercizioDB6.Model;
using Microsoft.Data.Sqlite;

namespace EsercizioDB6.Service
{
    public class ServiceRubrica : IServiceRubrica
    {
        private readonly string _connettingString;
        public ServiceRubrica(IConfiguration config) 
        {
            _connettingString = config.GetConnectionString("Default") ?? ("Data Source= app.db");
            EnsureDB();
        }
        public void EnsureDB() 
        {
            using var conn = new SqliteConnection(_connettingString);
            conn.Open();
            using var cmd = conn.CreateCommand();
            cmd.CommandText = @"CREATE TABLE IF NOT EXISTS Contatti(
                                Id INTEGER PRIMARY KEY AUTOINCREMENT,
                                Nome TEXT NOT NULL,
                                NumeroTelefono TEXT NOT NULL,
                                Email TEXT NOT NULL)";

            cmd.ExecuteNonQuery();
        }
        public IEnumerable<Contatto> GetAll()
        {
            using var conn = new SqliteConnection(_connettingString);
            conn.Open();
            using var cmd = conn.CreateCommand();
            cmd.CommandText = @"SELECT  * FROM Contatti";
            var reader = cmd.ExecuteReader();
            var list = new List<Contatto>();

            while (reader.Read()) 
            {
                list.Add(new Contatto 
                {
                    Id=reader.GetInt32(0),
                    Nome=reader.GetString(1),
                    NumeroTelefono=reader.GetString(2),
                    Email=reader.GetString(3)
                });
            }
            return list;
        }

        public Contatto? GetById(int Id)
        {
            using var conn = new SqliteConnection(_connettingString);
            conn.Open();
            using var cmd = conn.CreateCommand();
            cmd.CommandText = @"SELECT * FROM Contatti WHERE $Id=Id";
            cmd.Parameters.AddWithValue("$Id",Id);
            var reader = cmd.ExecuteReader();

            if (!reader.Read()) return null;
            return new Contatto 
            {
                Id = reader.GetInt32(0),
                Nome = reader.GetString(1),
                NumeroTelefono = reader.GetString(2),
                Email = reader.GetString(3)

            };
                     



        }
        public Contatto Add(Contatto contatto)
        {
            using var conn = new SqliteConnection(_connettingString);
            conn.Open();
            using var cmd = conn.CreateCommand();
            cmd.CommandText = @"INSERT INTO Contatti (Nome,NumeroTelefono,Email)
                                VALUES ($Nome,$NumeroTelefono,$Email);
                                SELECT last_insert_rowid();";
            cmd.Parameters.AddWithValue("$Nome",contatto.Nome);
            cmd.Parameters.AddWithValue("$NumeroTelefono",contatto.NumeroTelefono);
            cmd.Parameters.AddWithValue("$Email",contatto.Email);
            contatto.Id = Convert.ToInt32(cmd.ExecuteScalar());
            return contatto;

        }

        public bool Update(int Id, Contatto contatto)
        {
            using var conn = new SqliteConnection(_connettingString);
            conn.Open();
            using var cmd = conn.CreateCommand();
            cmd.CommandText = @"UPDATE Contatti 
                                SET Id=$Id,Nome=$Nome,NumeroTelefono=$NumeroTelefono,Email=$Email
                                WHERE $Id=Id";
            cmd.Parameters.AddWithValue("$Id", Id);
            cmd.Parameters.AddWithValue("$Nome", contatto.Nome);
            cmd.Parameters.AddWithValue("$NumeroTelefono", contatto.NumeroTelefono);
            cmd.Parameters.AddWithValue("$Email", contatto.Email);
            return cmd.ExecuteNonQuery() > 0;


        }

        public bool Delete(int Id)
        {
            using var conn = new SqliteConnection(_connettingString);
            conn.Open();
            using var cmd = conn.CreateCommand();
            cmd.CommandText = @"DELETE FROM Contatti 
                                WHERE $Id=Id";
            cmd.Parameters.AddWithValue("$Id", Id);
            return cmd.ExecuteNonQuery() > 0;

        }

       

    }
}
