using Microsoft.Data.SqlClient;

namespace GameManager.DAL
{
    public class clsGameData
    {
        private readonly string _connectionString;

        public clsGameData(IConfiguration config)
        {
            _connectionString = config.GetConnectionString("Default")!;
        }

        public List<(int Id, string Name)> GetCategories()
        {
            var list = new List<(int, string)>();
            using var conn = new SqlConnection(_connectionString);
            conn.Open();
            using var cmd = new SqlCommand("SELECT Id, Name FROM Categories WHERE IsActive = 1 ORDER BY Name", conn);
            using var reader = cmd.ExecuteReader();
            while (reader.Read())
                list.Add((reader.GetInt32(0), reader.GetString(1)));
            return list;
        }

        public List<(int Id, string Name, decimal Price)> GetGamesByCategory(int categoryId)
        {
            var list = new List<(int, string, decimal)>();
            using var conn = new SqlConnection(_connectionString);
            conn.Open();
            using var cmd = new SqlCommand(
                "SELECT Id, Name, Price FROM Games WHERE CategoryId = @c AND IsActive = 1 ORDER BY Name", conn);
            cmd.Parameters.AddWithValue("@c", categoryId);
            using var reader = cmd.ExecuteReader();
            while (reader.Read())
                list.Add((reader.GetInt32(0), reader.GetString(1), reader.GetDecimal(2)));
            return list;
        }

        public int AddCategory(string name)
        {
            using var conn = new SqlConnection(_connectionString);
            conn.Open();
            using var cmd = new SqlCommand("INSERT INTO Categories (Name) OUTPUT INSERTED.Id VALUES (@name)", conn);
            cmd.Parameters.AddWithValue("@name", name);
            return (int)cmd.ExecuteScalar()!;
        }

        public void UpdateCategory(int id, string name)
        {
            using var conn = new SqlConnection(_connectionString);
            conn.Open();
            using var cmd = new SqlCommand("UPDATE Categories SET Name = @name WHERE Id = @id", conn);
            cmd.Parameters.AddWithValue("@name", name);
            cmd.Parameters.AddWithValue("@id", id);
            cmd.ExecuteNonQuery();
        }

        public void DeleteCategory(int id)
        {
            using var conn = new SqlConnection(_connectionString);
            conn.Open();
            using var cmd = new SqlCommand("UPDATE Categories SET IsActive = 0 WHERE Id = @id", conn);
            cmd.Parameters.AddWithValue("@id", id);
            cmd.ExecuteNonQuery();
        }

        public int AddGame(int categoryId, string name, decimal price)
        {
            using var conn = new SqlConnection(_connectionString);
            conn.Open();
            using var cmd = new SqlCommand(
                "INSERT INTO Games (CategoryId, Name, Price) OUTPUT INSERTED.Id VALUES (@cid, @name, @price)", conn);
            cmd.Parameters.AddWithValue("@cid", categoryId);
            cmd.Parameters.AddWithValue("@name", name);
            cmd.Parameters.AddWithValue("@price", price);
            return (int)cmd.ExecuteScalar()!;
        }

        public void UpdateGame(int id, int categoryId, string name, decimal price)
        {
            using var conn = new SqlConnection(_connectionString);
            conn.Open();
            using var cmd = new SqlCommand(
                "UPDATE Games SET CategoryId = @cid, Name = @name, Price = @price WHERE Id = @id", conn);
            cmd.Parameters.AddWithValue("@cid", categoryId);
            cmd.Parameters.AddWithValue("@name", name);
            cmd.Parameters.AddWithValue("@price", price);
            cmd.Parameters.AddWithValue("@id", id);
            cmd.ExecuteNonQuery();
        }

        public void DeleteGame(int id)
        {
            using var conn = new SqlConnection(_connectionString);
            conn.Open();
            using var cmd = new SqlCommand("UPDATE Games SET IsActive = 0 WHERE Id = @id", conn);
            cmd.Parameters.AddWithValue("@id", id);
            cmd.ExecuteNonQuery();
        }
    }
}