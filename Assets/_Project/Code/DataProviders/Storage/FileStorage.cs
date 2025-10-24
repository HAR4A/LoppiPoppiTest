using System;
using System.IO;
using System.Text;
using _Project.Code.DataProviders.Interfaces;
using Cysharp.Threading.Tasks;
using Newtonsoft.Json;
using UnityEngine;

namespace _Project.Code.DataProviders.Storage
{
    public class FileStorage : IDataStorage
    {
        private const string FolderName = "UserData";
        private string RootPath => Path.Combine(Application.persistentDataPath, FolderName);

        public async UniTask<T> LoadState<T>() where T : new()
        {
            try
            {
                var filePath = GetFilePath(typeof(T).Name);
                if (!File.Exists(filePath))
                    return new T();

                var json = await ReadFileAsync(filePath);
                var obj = JsonConvert.DeserializeObject<T>(json);
                return obj ?? new T();
            }
            catch (Exception ex)
            {
                Debug.LogError($"[FileStorage] LoadState<{typeof(T).Name}> failed: {ex}");
                return new T();
            }
        }

        public async UniTask SaveState<T>(T state)
        {
            try
            {
                var filePath = GetFilePath(typeof(T).Name);
                Directory.CreateDirectory(RootPath);
                var json = JsonConvert.SerializeObject(state, Formatting.Indented);
                await WriteFileAsync(filePath, json);
            }
            catch (Exception ex)
            {
                Debug.LogError($"[FileStorage] SaveState<{typeof(T).Name}> failed: {ex}");
            }
        }

        private string GetFilePath(string name) => Path.Combine(RootPath, $"{name}.json");

        private static async UniTask<string> ReadFileAsync(string path)
        {
            using var reader = new StreamReader(path, Encoding.UTF8);
            return await reader.ReadToEndAsync();
        }

        private static async UniTask WriteFileAsync(string path, string data)
        {
            using var writer = new StreamWriter(path, false, Encoding.UTF8);
            await writer.WriteAsync(data);
        }
    }
}