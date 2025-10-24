using _Project.Code.ApplicationContracts;
using Cysharp.Threading.Tasks;

namespace _Project.Code.ApplicationLogic.UseCases
{
    public class SaveStateUseCase
    {
        private readonly IStateService _stateService;

        public SaveStateUseCase(IStateService stateService)
        {
            _stateService = stateService;
        }

        public UniTask Execute(AppState state) => _stateService.SaveAsync(state);
    }
}