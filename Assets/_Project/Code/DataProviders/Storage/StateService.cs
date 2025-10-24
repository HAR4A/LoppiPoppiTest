using _Project.Code.ApplicationContracts;
using _Project.Code.DataProviders.Interfaces;
using Cysharp.Threading.Tasks;

namespace _Project.Code.DataProviders.Storage
{
    public class StateService : IStateService
    {
        private readonly IDataStorage _storage;

        public StateService(IDataStorage storage)
        {
            _storage = storage;
        }

        public async UniTask<AppState> LoadAsync()
        {
            var calculatorState = await _storage.LoadState<CalculatorState>();
            var state = new AppState
            {
                Input = calculatorState.Input,
                History = calculatorState.History ?? new()
            };
            return state;
        }

        public async UniTask SaveAsync(AppState state)
        {
            var calculatorState = new CalculatorState
            {
                Input = state.Input,
                History = new(state.History)
            };
            await _storage.SaveState(calculatorState);
        }
    }
}