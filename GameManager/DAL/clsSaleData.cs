using Microsoft.Data.SqlClient;

namespace GameManager.DAL
{
    public class clsSaleData
    {
        private readonly string _connectionString;

        public clsSaleData(IConfiguration config)
        {
            _connectionString = config.GetConnectionString("Default")!;
        }

        public int SaveSale(string userName, List<(int GameId, string Name, decimal Price, int Qty)> items)
        {
            decimal total = items.Sum(i => i.Price * i.Qty);

            using var conn = new SqlConnection(_connectionString);
            conn.Open();
            using var tran = conn.BeginTransaction();

            int saleId;
            using (var cmd = new SqlCommand(
                "INSERT INTO Sales (UserName, Total) OUTPUT INSERTED.Id VALUES (@u, @t)", conn, tran))
            {
                cmd.Parameters.AddWithValue("@u", userName);
                cmd.Parameters.AddWithValue("@t", total);
                saleId = (int)cmd.ExecuteScalar()!;
            }

            InsertItems(conn, tran, saleId, items);

            tran.Commit();
            return saleId;
        }

        private void InsertItems(SqlConnection conn, SqlTransaction tran, int saleId,
            List<(int GameId, string Name, decimal Price, int Qty)> items)
        {
            foreach (var item in items)
            {
                using var cmd = new SqlCommand(
                    "INSERT INTO SaleItems (SaleId, GameId, GameName, Price, Qty) VALUES (@s, @g, @n, @p, @q)", conn, tran);
                cmd.Parameters.AddWithValue("@s", saleId);
                cmd.Parameters.AddWithValue("@g", item.GameId);
                cmd.Parameters.AddWithValue("@n", item.Name);
                cmd.Parameters.AddWithValue("@p", item.Price);
                cmd.Parameters.AddWithValue("@q", item.Qty);
                cmd.ExecuteNonQuery();
            }
        }

        public List<(int Id, DateTime SaleDate, string UserName, decimal Total)> GetAll(int take = 300)
        {
            var list = new List<(int, DateTime, string, decimal)>();
            using var conn = new SqlConnection(_connectionString);
            conn.Open();
            using var cmd = new SqlCommand(
                "SELECT TOP (@take) Id, SaleDate, UserName, Total FROM Sales ORDER BY SaleDate DESC", conn);
            cmd.Parameters.AddWithValue("@take", take);
            using var reader = cmd.ExecuteReader();
            while (reader.Read())
                list.Add((reader.GetInt32(0), reader.GetDateTime(1), reader.GetString(2), reader.GetDecimal(3)));
            return list;
        }

        public (int Id, DateTime SaleDate, string UserName, decimal Total,
            List<(int GameId, string Name, decimal Price, int Qty)> Items)? GetById(int id)
        {
            using var conn = new SqlConnection(_connectionString);
            conn.Open();

            int saleId; DateTime saleDate; string userName; decimal total;
            using (var cmd = new SqlCommand("SELECT Id, SaleDate, UserName, Total FROM Sales WHERE Id = @id", conn))
            {
                cmd.Parameters.AddWithValue("@id", id);
                using var reader = cmd.ExecuteReader();
                if (!reader.Read()) return null;
                saleId = reader.GetInt32(0);
                saleDate = reader.GetDateTime(1);
                userName = reader.GetString(2);
                total = reader.GetDecimal(3);
            }

            var items = new List<(int, string, decimal, int)>();
            using (var cmd = new SqlCommand(
                "SELECT GameId, GameName, Price, Qty FROM SaleItems WHERE SaleId = @id", conn))
            {
                cmd.Parameters.AddWithValue("@id", id);
                using var reader = cmd.ExecuteReader();
                while (reader.Read())
                    items.Add((reader.GetInt32(0), reader.GetString(1), reader.GetDecimal(2), reader.GetInt32(3)));
            }

            return (saleId, saleDate, userName, total, items);
        }

        public void UpdateSale(int id, List<(int GameId, string Name, decimal Price, int Qty)> items)
        {
            decimal total = items.Sum(i => i.Price * i.Qty);

            using var conn = new SqlConnection(_connectionString);
            conn.Open();
            using var tran = conn.BeginTransaction();

            using (var cmd = new SqlCommand("DELETE FROM SaleItems WHERE SaleId = @id", conn, tran))
            {
                cmd.Parameters.AddWithValue("@id", id);
                cmd.ExecuteNonQuery();
            }

            InsertItems(conn, tran, id, items);

            using (var cmd = new SqlCommand("UPDATE Sales SET Total = @t WHERE Id = @id", conn, tran))
            {
                cmd.Parameters.AddWithValue("@t", total);
                cmd.Parameters.AddWithValue("@id", id);
                cmd.ExecuteNonQuery();
            }

            tran.Commit();
        }

        public void DeleteSale(int id)
        {
            using var conn = new SqlConnection(_connectionString);
            conn.Open();
            using var tran = conn.BeginTransaction();

            using (var cmd = new SqlCommand("DELETE FROM SaleItems WHERE SaleId = @id", conn, tran))
            {
                cmd.Parameters.AddWithValue("@id", id);
                cmd.ExecuteNonQuery();
            }
            using (var cmd = new SqlCommand("DELETE FROM Sales WHERE Id = @id", conn, tran))
            {
                cmd.Parameters.AddWithValue("@id", id);
                cmd.ExecuteNonQuery();
            }

            tran.Commit();
        }
    }
}