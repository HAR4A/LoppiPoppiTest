using _Project.Code.ApplicationContracts;
using _Project.Code.ApplicationLogic.Interfaces;
using _Project.Code.ApplicationLogic.UseCases;
using _Project.Code.BusinessLogic.Models;
using _Project.Code.MessagesBoxLogic.Interfaces;
using _Project.Code.UILayer.Views.Interfaces;
using Cysharp.Threading.Tasks;

namespace _Project.Code.ApplicationLogic.Presenters
{
    public class CalculatorPresenter : ICalculatorPresenter
    {
        private const string ErrorTextOutput = "Error";
        private const string CheckExpressionTextOutput = "Please check your expression";

        private readonly ComputeUseCase _computeUseCase;
        private readonly LoadStateUseCase _loadState;
        private readonly SaveStateUseCase _saveState;
        private readonly IHistoryService _history;
        private readonly IMessageBoxService _messageBox;
        private readonly IStateService _stateService;
        private ICalculatorView _view;
        private string _lastInput = string.Empty;

        public CalculatorPresenter(
            ComputeUseCase computeUseCase,
            LoadStateUseCase loadState,
            SaveStateUseCase saveState,
            IHistoryService history,
            IMessageBoxService messageBox,
            IStateService stateService)
        {
            _computeUseCase = computeUseCase;
            _loadState = loadState;
            _saveState = saveState;
            _history = history;
            _messageBox = messageBox;
            _stateService = stateService;
        }

        public async UniTask InitAsync()
        {
            var state = await _loadState.Execute();
            _lastInput = state.Input ?? string.Empty;

            if (_view != null)
            {
                _view.SetInput(_lastInput);
                
                _history.Clear();      

                foreach (var entry in state.History)
                {
                    _history.Add(entry);
                    _view.AppendHistory(entry);
                }

                if (state.History.Count > 0)
                    _view.ShowOutput(state.History[^1].Output);
                else
                    _view.ShowOutput(string.Empty);
            }
        }

        public void Attach(ICalculatorView view)
        {
            _view = view;
            _view.OnResultClicked += OnResultClicked;
            _view.OnInputChanged += OnInputChanged;
        }

        public void Detach()
        {
            if (_view == null)
                return;

            _view.OnResultClicked -= OnResultClicked;
            _view.OnInputChanged -= OnInputChanged;
            _view = null;
        }

        private async void OnResultClicked()
        {
            if (_view == null)
                return;

            string input = _lastInput;
            var result = _computeUseCase.Execute(input);

            if (!result.IsSuccess)
            {
                _view.ShowOutput(ErrorTextOutput);

                var entry = new HistoryEntry(input, ErrorTextOutput, true);
                _history.Add(entry);
                _view.AppendHistory(entry);

                await _messageBox.ShowError(ErrorTextOutput, CheckExpressionTextOutput);

                _view.SetInput(string.Empty);
                _lastInput = string.Empty;

                var errorState = new AppState
                {
                    Input = string.Empty,
                    History = new(_history.All)
                };
                await _saveState.Execute(errorState);
                return;
            }

            var valueText = result.Value.ToString();
            _view.ShowOutput(valueText);

            var historyEntry = new HistoryEntry(input, valueText, false);
            _history.Add(historyEntry);
            _view.AppendHistory(historyEntry);

            _view.SetInput(string.Empty);
            _lastInput = string.Empty;

            var state = new AppState
            {
                Input = string.Empty,
                History = new(_history.All)
            };
            await _saveState.Execute(state);
        }

        private void OnInputChanged(string input)
        {
            _lastInput = input;
        }
    }
}