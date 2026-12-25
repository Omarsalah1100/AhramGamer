using GameManager.DAL;

namespace GameManager.BLL
{
    public class clsActivityLog
    {
        private readonly clsActivityLogData _data;

        public clsActivityLog(clsActivityLogData data)
        {
            _data = data;
        }

        public void Log(string userName, string action, string? details = null) =>
            _data.Log(userName, action, details);

        public List<(int Id, DateTime LogDate, string UserName, string Action, string? Details)> GetAll(int take = 300) =>
            _data.GetAll(take);
    }
}