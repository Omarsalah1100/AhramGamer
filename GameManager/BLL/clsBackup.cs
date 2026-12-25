using GameManager.DAL;

namespace GameManager.BLL
{
    public class clsBackup
    {
        private readonly clsBackupData _data;

        public clsBackup(clsBackupData data)
        {
            _data = data;
        }

        public string Backup(string folder) => _data.Backup(folder);

        public List<(string FileName, DateTime Modified, long SizeBytes)> ListBackups(string folder) => _data.ListBackups(folder);

        public void Restore(string folder, string fileName) => _data.Restore(folder, fileName);
    }
}