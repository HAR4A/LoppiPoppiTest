using _Project.Code.ApplicationContracts;
using _Project.Code.ApplicationLogic.Interfaces;
using _Project.Code.ApplicationLogic.Presenters;
using _Project.Code.ApplicationLogic.Services;
using _Project.Code.ApplicationLogic.UseCases;
using _Project.Code.BusinessLogic.Interfaces;
using _Project.Code.BusinessLogic.Services;
using _Project.Code.DataProviders.Interfaces;
using _Project.Code.DataProviders.Storage;
using _Project.Code.MessagesBoxLogic.Implementation;
using _Project.Code.MessagesBoxLogic.Interfaces;
using _Project.Code.UILayer.Views.Interfaces;
using Zenject;

namespace _Project.Code.Infrastructure.Installers
{
    public class ServiceInstaller : MonoInstaller
    {
        public override void InstallBindings()
        {
            Container.Bind<IValidationService>().To<ValidationService>().AsSingle();
            Container.Bind<IExpressionParser>().To<ExpressionParser>().AsSingle();
            Container.Bind<IAdditionCalculator>().To<AdditionCalculator>().AsSingle();

            Container.Bind<IDataStorage>().To<FileStorage>().AsSingle();
            Container.Bind<IStateService>().To<StateService>().AsSingle();

            Container.Bind<IInputService>().To<InputService>().AsSingle();
            Container.Bind<IHistoryService>().To<HistoryService>().AsSingle();
            Container.Bind<ICalculatorPresenter>().To<CalculatorPresenter>().AsSingle();

            Container.Bind<IMessageBoxService>().To<MessageBoxServiceUGUI>().AsSingle();
            Container.Bind<MessageBoxView>().FromComponentInHierarchy().AsSingle();
            
            Container.Bind<ComputeUseCase>().AsTransient();
            Container.Bind<LoadStateUseCase>().AsTransient();
            Container.Bind<SaveStateUseCase>().AsTransient();
        }
    }
}
