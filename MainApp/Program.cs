string connectionString = "Server=localhost;Database=home;Username=postgres;Password=m.613524";
using var connection = new NpgsqlConnection(connectionString);
connection.Open();