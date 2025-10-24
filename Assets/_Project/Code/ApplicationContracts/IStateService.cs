using Cysharp.Threading.Tasks;

namespace _Project.Code.ApplicationContracts
{
    public interface IStateService
    {
        UniTask<AppState> LoadAsync();
        UniTask SaveAsync(AppState state);
    }
}