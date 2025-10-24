using _Project.Code.MessagesBoxLogic.Interfaces;
using Cysharp.Threading.Tasks;

namespace _Project.Code.MessagesBoxLogic.Implementation
{
   
    public class MessageBoxServiceUGUI : IMessageBoxService
    {
        private readonly MessageBoxView _view;

        public MessageBoxServiceUGUI(MessageBoxView view)
        {
            _view = view;
        }

        public async UniTask ShowError(string title, string message)
        {
            _view.SetText(title, message);
            _view.Show();
            await _view.WaitForCloseAsync();
        }
    }
}