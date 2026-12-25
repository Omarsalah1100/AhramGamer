using GameManager.DAL;

namespace GameManager.BLL
{
    public class clsSale
    {
        private readonly clsSaleData _data;

        public clsSale(clsSaleData data)
        {
            _data = data;
        }

        public int SaveSale(string userName, List<(int GameId, string Name, decimal Price, int Qty)> items) =>
            _data.SaveSale(userName, items);

        public List<(int Id, DateTime SaleDate, string UserName, decimal Total)> GetAll(int take = 300) =>
            _data.GetAll(take);

        public (int Id, DateTime SaleDate, string UserName, decimal Total,
            List<(int GameId, string Name, decimal Price, int Qty)> Items)? GetById(int id) =>
            _data.GetById(id);

        public void UpdateSale(int id, List<(int GameId, string Name, decimal Price, int Qty)> items) =>
            _data.UpdateSale(id, items);

        public void DeleteSale(int id) => _data.DeleteSale(id);
    }
}