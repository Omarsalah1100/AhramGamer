using Microsoft.Data.SqlClient;

namespace GameManager.DAL
{
    public class clsUserData
    {
        private readonly string _connectionString;

        public clsUserData(IConfiguration config)
        {
            _connectionString = config.GetConnectionString("Default")!;
        }

        public (int Id, string UserName, string PasswordHash, string Role)? GetByUserName(string userName)
        {
            using var conn = new SqlConnection(_connectionString);
            conn.Open();
            using var cmd = new SqlCommand(
                "SELECT Id, UserName, PasswordHash, Role FROM Users WHERE UserName = @u AND IsActive = 1", conn);
            cmd.Parameters.AddWithValue("@u", userName);

            using var reader = cmd.ExecuteReader();
            if (reader.Read())
            {
                return (reader.GetInt32(0), reader.GetString(1), reader.GetString(2), reader.GetString(3));
            }
            return null;
        }

        public List<(int Id, string UserName, string Role, bool IsActive)> GetAll()
        {
            var list = new List<(int, string, string, bool)>();
            using var conn = new SqlConnection(_connectionString);
            conn.Open();
            using var cmd = new SqlCommand("SELECT Id, UserName, Role, IsActive FROM Users ORDER BY UserName", conn);
            using var reader = cmd.ExecuteReader();
            while (reader.Read())
                list.Add((reader.GetInt32(0), reader.GetString(1), reader.GetString(2), reader.GetBoolean(3)));
            return list;
        }

        public int AddUser(string userName, string password, string role)
        {
            using var conn = new SqlConnection(_connectionString);
            conn.Open();
            using var cmd = new SqlCommand(
                "INSERT INTO Users (UserName, PasswordHash, Role) OUTPUT INSERTED.Id VALUES (@u, @p, @r)", conn);
            cmd.Parameters.AddWithValue("@u", userName);
            cmd.Parameters.AddWithValue("@p", password);
            cmd.Parameters.AddWithValue("@r", role);
            return (int)cmd.ExecuteScalar()!;
        }

        public void UpdateUser(int id, string userName, string? password, string role, bool isActive)
        {
            using var conn = new SqlConnection(_connectionString);
            conn.Open();

            string sql = password == null
                ? "UPDATE Users SET UserName = @u, Role = @r, IsActive = @a WHERE Id = @id"
                : "UPDATE Users SET UserName = @u, PasswordHash = @p, Role = @r, IsActive = @a WHERE Id = @id";

            using var cmd = new SqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@u", userName);
            cmd.Parameters.AddWithValue("@r", role);
            cmd.Parameters.AddWithValue("@a", isActive);
            cmd.Parameters.AddWithValue("@id", id);
            if (password != null)
                cmd.Parameters.AddWithValue("@p", password);

            cmd.ExecuteNonQuery();
        }

        public void DeleteUser(int id)
        {
            using var conn = new SqlConnection(_connectionString);
            conn.Open();
            using var cmd = new SqlCommand("UPDATE Users SET IsActive = 0 WHERE Id = @id", conn);
            cmd.Parameters.AddWithValue("@id", id);
            cmd.ExecuteNonQuery();
        }

        public void ChangePassword(string userName, string newPassword)
        {
            using var conn = new SqlConnection(_connectionString);
            conn.Open();
            using var cmd = new SqlCommand("UPDATE Users SET PasswordHash = @p WHERE UserName = @u", conn);
            cmd.Parameters.AddWithValue("@p", newPassword);
            cmd.Parameters.AddWithValue("@u", userName);
            cmd.ExecuteNonQuery();
        }
    }
}