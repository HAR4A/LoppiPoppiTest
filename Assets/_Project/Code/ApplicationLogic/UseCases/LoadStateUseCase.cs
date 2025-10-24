using _Project.Code.ApplicationContracts;
using Cysharp.Threading.Tasks;

namespace _Project.Code.ApplicationLogic.UseCases
{
    public class LoadStateUseCase
    {
        private readonly IStateService _stateService;

        public LoadStateUseCase(IStateService stateService)
        {
            _stateService = stateService;
        }

        public UniTask<AppState> Execute() => _stateService.LoadAsync();
    }
}