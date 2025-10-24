using System.Collections.Generic;
using Cysharp.Threading.Tasks;
using UnityEngine;
using Zenject;

namespace _Project.Code.Infrastructure
{
    public class Bootstrapper : MonoBehaviour
    {
        [Inject] private IEnumerable<IInitializeService> _initializeServices;

        private async void Start()
        {
            if (_initializeServices == null)
            {
                Debug.LogError("Bootstrapper: _initializeServices == null! Check SceneContext and Installers.");
                return;
            }

            await RunInitialization();
        }

        private async UniTask RunInitialization()
        {
            foreach (var service in _initializeServices)
            {
                if (service == null)
                {
                    Debug.LogError("Bootstrapper: _initializeServices == null! One or more services is not in list");
                    continue;
                }

                try
                {
                    await service.InitializeAsync();
                    Debug.Log($"Initialized: {service.GetType().Name}");
                }
                catch (System.Exception ex)
                {
                    Debug.LogError($"Initialization error {service.GetType().Name}: {ex}");
                    return;
                }
            }

            Debug.Log("All services initialized.");
        }
    }
}