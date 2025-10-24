using Cysharp.Threading.Tasks;

namespace _Project.Code.MessagesBoxLogic.Interfaces
{
    public interface IMessageBoxService
    {
        UniTask ShowError(string title, string message);
    }
}