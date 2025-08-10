using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Pattern1_Piece_jointe_D.Z_17._07._25
{
    public class AppConfig
    {
        // Приватное статическое поле для хранения единственного экземпляра
        private static readonly AppConfig _instance = new AppConfig();

        // Хранилище настроек
        private Dictionary<string, string> _settings;

        // Приватный конструктор — чтобы нельзя было создать экземпляр извне
        private AppConfig()
        {
            _settings = new Dictionary<string, string>();
        }

        // Публичное свойство для доступа к экземпляру
        public static AppConfig Instance
        {
            get { return _instance; }
        }

        // Метод для добавления или обновления настройки
        public void SetSetting(string key, string value)
        {
            _settings[key] = value;
        }

        // Метод для получения настройки
        public string GetSetting(string key)
        {
            return _settings.ContainsKey(key) ? _settings[key] : null;
        }
    }
}
