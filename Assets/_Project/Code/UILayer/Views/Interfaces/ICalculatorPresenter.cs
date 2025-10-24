using Cysharp.Threading.Tasks;

namespace _Project.Code.UILayer.Views.Interfaces
{
    public interface ICalculatorPresenter
    {
        UniTask InitAsync();
        void Attach(ICalculatorView view);
        void Detach();
    }
}