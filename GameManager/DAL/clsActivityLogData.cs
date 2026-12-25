using Microsoft.Data.SqlClient;

namespace GameManager.DAL
{
    public class clsActivityLogData
    {
        private readonly string _connectionString;

        public clsActivityLogData(IConfiguration config)
        {
            _connectionString = config.GetConnectionString("Default")!;
        }

        public void Log(string userName, string action, string? details)
        {
            using var conn = new SqlConnection(_connectionString);
            conn.Open();
            using var cmd = new SqlCommand(
                "INSERT INTO ActivityLog (UserName, Action, Details) VALUES (@u, @a, @d)", conn);
            cmd.Parameters.AddWithValue("@u", userName);
            cmd.Parameters.AddWithValue("@a", action);
            cmd.Parameters.AddWithValue("@d", (object?)details ?? DBNull.Value);
            cmd.ExecuteNonQuery();
        }

        public List<(int Id, DateTime LogDate, string UserName, string Action, string? Details)> GetAll(int take = 300)
        {
            var list = new List<(int, DateTime, string, string, string?)>();
            using var conn = new SqlConnection(_connectionString);
            conn.Open();
            using var cmd = new SqlCommand(
                "SELECT TOP (@take) Id, LogDate, UserName, Action, Details FROM ActivityLog ORDER BY LogDate DESC", conn);
            cmd.Parameters.AddWithValue("@take", take);
            using var reader = cmd.ExecuteReader();
            while (reader.Read())
                list.Add((
                    reader.GetInt32(0),
                    reader.GetDateTime(1),
                    reader.GetString(2),
                    reader.GetString(3),
                    reader.IsDBNull(4) ? null : reader.GetString(4)));
            return list;
        }
    }
}