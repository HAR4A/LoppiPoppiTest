using _Project.Code.UILayer.Views.Interfaces;
using UnityEngine;
using UnityEngine.Serialization;
using Zenject;

namespace _Project.Code.UILayer.Views
{
    public class CalculatorCanvas : MonoBehaviour
    {
        [SerializeField] private CalculatorView _calculatorView;
        [Inject] private ICalculatorPresenter _presenter;

        private async void Start()
        {
            if (_calculatorView == null)
            {
                Debug.LogError("CalculatorCanvas: calculatorView not assigned");
                return;
            }

            if (_presenter == null)
            {
                Debug.LogError("CalculatorCanvas: presenter not injected");
                return;
            }

            _presenter.Attach(_calculatorView);
            await _presenter.InitAsync();
        }

        private void OnDestroy()
        {
            _presenter.Detach();
        }
    }
}