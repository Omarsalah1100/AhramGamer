using Microsoft.Data.SqlClient;

namespace GameManager.DAL
{
    public class clsBackupData
    {
        private readonly string _connectionString;
        private readonly string _dbName;

        public clsBackupData(IConfiguration config)
        {
            _connectionString = config.GetConnectionString("Default")!;
            var builder = new SqlConnectionStringBuilder(_connectionString);
            _dbName = builder.InitialCatalog;
        }

        private string MasterConnectionString()
        {
            var builder = new SqlConnectionStringBuilder(_connectionString);
            builder.InitialCatalog = "master";
            return builder.ConnectionString;
        }

        // ياخذ نسخة احتياطية .bak بمجلد معين - هذا الملف ينكدر ينگل (فلاشة/نقل) لحاسبة ثانية ويتسوى له Restore هناك
        public string Backup(string folder)
        {
            if (!Directory.Exists(folder))
                Directory.CreateDirectory(folder);

            var fileName = $"{_dbName}_{DateTime.Now:yyyyMMdd_HHmmss}.bak";
            var fullPath = Path.Combine(folder, fileName);

            using var conn = new SqlConnection(_connectionString);
            conn.Open();
            using var cmd = new SqlCommand(
                $"BACKUP DATABASE [{_dbName}] TO DISK = @path WITH INIT, STATS = 10", conn);
            cmd.CommandTimeout = 300;
            cmd.Parameters.AddWithValue("@path", fullPath);
            cmd.ExecuteNonQuery();

            return fileName;
        }

        public List<(string FileName, DateTime Modified, long SizeBytes)> ListBackups(string folder)
        {
            var result = new List<(string, DateTime, long)>();
            if (!Directory.Exists(folder)) return result;

            var files = Directory.GetFiles(folder, "*.bak")
                .Select(f => new FileInfo(f))
                .OrderByDescending(f => f.LastWriteTime);

            foreach (var f in files)
                result.Add((f.Name, f.LastWriteTime, f.Length));

            return result;
        }

        // يرجع قاعدة البيانات لحالة ملف .bak معين - يصير لازم وضع المستخدم وحيد وقت الاستعادة
        public void Restore(string folder, string fileName)
        {
            var fullPath = Path.Combine(folder, fileName);
            if (!File.Exists(fullPath))
                throw new FileNotFoundException("ملف النسخة الاحتياطية غير موجود", fullPath);

            using var conn = new SqlConnection(MasterConnectionString());
            conn.Open();

            using (var cmd1 = new SqlCommand($"ALTER DATABASE [{_dbName}] SET SINGLE_USER WITH ROLLBACK IMMEDIATE", conn))
                cmd1.ExecuteNonQuery();

            try
            {
                using var cmd2 = new SqlCommand($"RESTORE DATABASE [{_dbName}] FROM DISK = @path WITH REPLACE", conn);
                cmd2.CommandTimeout = 300;
                cmd2.Parameters.AddWithValue("@path", fullPath);
                cmd2.ExecuteNonQuery();
            }
            finally
            {
                using var cmd3 = new SqlCommand($"ALTER DATABASE [{_dbName}] SET MULTI_USER", conn);
                cmd3.ExecuteNonQuery();
            }
        }
    }
}