using Microsoft.Data.SqlClient;

namespace GameManager.DAL
{
    public class clsSettingsData
    {
        private readonly string _connectionString;

        public clsSettingsData(IConfiguration config)
        {
            _connectionString = config.GetConnectionString("Default")!;
        }

        public (string StoreName, string? Address, string? Phone, string? BackupFolder) Get()
        {
            using var conn = new SqlConnection(_connectionString);
            conn.Open();
            using var cmd = new SqlCommand("SELECT StoreName, Address, Phone, BackupFolder FROM StoreSettings WHERE Id = 1", conn);
            using var reader = cmd.ExecuteReader();
            if (reader.Read())
                return (
                    reader.GetString(0),
                    reader.IsDBNull(1) ? null : reader.GetString(1),
                    reader.IsDBNull(2) ? null : reader.GetString(2),
                    reader.IsDBNull(3) ? null : reader.GetString(3));
            return ("AhramGame", null, null, null);
        }

        public void Update(string storeName, string? address, string? phone)
        {
            using var conn = new SqlConnection(_connectionString);
            conn.Open();
            using var cmd = new SqlCommand(
                "UPDATE StoreSettings SET StoreName = @n, Address = @a, Phone = @p WHERE Id = 1", conn);
            cmd.Parameters.AddWithValue("@n", storeName);
            cmd.Parameters.AddWithValue("@a", (object?)address ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@p", (object?)phone ?? DBNull.Value);
            cmd.ExecuteNonQuery();
        }

        public void UpdateBackupFolder(string folder)
        {
            using var conn = new SqlConnection(_connectionString);
            conn.Open();
            using var cmd = new SqlCommand("UPDATE StoreSettings SET BackupFolder = @b WHERE Id = 1", conn);
            cmd.Parameters.AddWithValue("@b", folder);
            cmd.ExecuteNonQuery();
        }
    }
}