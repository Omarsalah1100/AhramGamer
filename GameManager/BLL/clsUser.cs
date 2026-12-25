using GameManager.DAL;

namespace GameManager.BLL
{
    public class clsUser
    {
        private readonly clsUserData _data;

        public clsUser(clsUserData data)
        {
            _data = data;
        }

        public (bool Success, string Role) Login(string userName, string password)
        {
            var user = _data.GetByUserName(userName);
            if (user == null) return (false, "");

            // حالياً مقارنة مباشرة (كلمة المرور التجريبية "1234" مخزنة بدون تشفير)
            // لاحقاً لما نبني شاشة "إضافة مستخدم" نحول لـ BCrypt
            if (user.Value.PasswordHash == password)
                return (true, user.Value.Role);

            return (false, "");
        }

        public List<(int Id, string UserName, string Role, bool IsActive)> GetAll() => _data.GetAll();

        public int AddUser(string userName, string password, string role) => _data.AddUser(userName, password, role);

        public void UpdateUser(int id, string userName, string? password, string role, bool isActive) =>
            _data.UpdateUser(id, userName, password, role, isActive);

        public void DeleteUser(int id) => _data.DeleteUser(id);

        public void ChangePassword(string userName, string newPassword) => _data.ChangePassword(userName, newPassword);
    }
}