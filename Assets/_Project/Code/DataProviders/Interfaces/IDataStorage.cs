using Cysharp.Threading.Tasks;

namespace _Project.Code.DataProviders.Interfaces
{
    public interface IDataStorage
    {
        UniTask<T> LoadState<T>() where T : new();
        UniTask SaveState<T>(T state);
    }
}