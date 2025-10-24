using Cysharp.Threading.Tasks;

namespace _Project.Code.Infrastructure
{
    public interface IInitializeService
    {
        UniTask InitializeAsync();
    }
}