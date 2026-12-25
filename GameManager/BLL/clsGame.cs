using GameManager.DAL;

namespace GameManager.BLL
{
    public class clsGame
    {
        private readonly clsGameData _data;

        public clsGame(clsGameData data)
        {
            _data = data;
        }

        public List<(int Id, string Name)> GetCategories() => _data.GetCategories();

        public List<(int Id, string Name, decimal Price)> GetGamesByCategory(int categoryId) => _data.GetGamesByCategory(categoryId);

        public int AddCategory(string name) => _data.AddCategory(name);
        public void UpdateCategory(int id, string name) => _data.UpdateCategory(id, name);
        public void DeleteCategory(int id) => _data.DeleteCategory(id);

        public int AddGame(int categoryId, string name, decimal price) => _data.AddGame(categoryId, name, price);
        public void UpdateGame(int id, int categoryId, string name, decimal price) => _data.UpdateGame(id, categoryId, name, price);
        public void DeleteGame(int id) => _data.DeleteGame(id);
    }
}