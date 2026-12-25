using GameManager.DAL;

namespace GameManager.BLL
{
    public class clsSettings
    {
        private readonly clsSettingsData _data;

        public clsSettings(clsSettingsData data)
        {
            _data = data;
        }

        public (string StoreName, string? Address, string? Phone, string? BackupFolder) Get() => _data.Get();

        public void Update(string storeName, string? address, string? phone) => _data.Update(storeName, address, phone);

        public void UpdateBackupFolder(string folder) => _data.UpdateBackupFolder(folder);
    }
}