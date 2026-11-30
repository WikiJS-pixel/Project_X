using System;
using System.IO;
using UnityEngine;
using MonstrInvest.Core;

namespace MonstrInvest.Game
{
    /// <summary>
    /// Хранит настройки в settings.json в Application.persistentDataPath.
    /// Битый или отсутствующий файл не ошибка: SettingsService возьмёт значения по умолчанию.
    /// </summary>
    public sealed class JsonFileSettingsStorage : ISettingsStorage
    {
        private const string FileName = "settings.json";
        private const string TempFileSuffix = ".tmp";

        private readonly string _path;

        public JsonFileSettingsStorage()
            : this(Path.Combine(Application.persistentDataPath, FileName))
        {
        }

        public JsonFileSettingsStorage(string path)
        {
            _path = path;
        }

        public bool TryLoad(out GameSettings settings)
        {
            settings = null;

            if (!File.Exists(_path))
            {
                return false;
            }

            try
            {
                string json = File.ReadAllText(_path);
                settings = JsonUtility.FromJson<GameSettings>(json);
                return settings != null;
            }
            catch (Exception exception) when (exception is ArgumentException || exception is IOException || exception is UnauthorizedAccessException)
            {
                // Файл повреждён или недоступен: ведём себя так, будто настроек нет.
                settings = null;
                return false;
            }
        }

        public void Save(GameSettings settings)
        {
            string json = JsonUtility.ToJson(settings, true);

            // Сначала пишем во временный файл, чтобы вылет посреди записи не оставил битый settings.json.
            string tempPath = _path + TempFileSuffix;
            File.WriteAllText(tempPath, json);
            File.Copy(tempPath, _path, true);
            File.Delete(tempPath);
        }
    }
}
