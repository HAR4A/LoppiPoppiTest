#if UNITY_EDITOR
using System.IO;
using _Project.Code.ApplicationContracts;
using _Project.Code.ApplicationLogic.Interfaces;
using _Project.Code.UILayer.Views;
using Cysharp.Threading.Tasks;
using UnityEditor;
using UnityEngine;
using Zenject;

namespace _Project.Code.Editor
{
    public static class ResetCalculatorTool
    {
        private const string FolderName = "UserData";
        private const string StateFileName = "CalculatorState.json";

        [MenuItem("Tools/Calculator/Clear History")]
        public static void ClearHistoryAndState()
        {
            var saveDir = Path.Combine(Application.persistentDataPath, FolderName);
            var savePath = Path.Combine(saveDir, StateFileName);

            if (File.Exists(savePath))
            {
                File.Delete(savePath);
                Debug.Log($"[CalculatorTools] Deleted: {savePath}");
            }
            else
            {
                Debug.Log($"[CalculatorTools] Save not found: {savePath}");
            }

            if (Application.isPlaying)
            {
                try
                {
                    var sceneContext = Object.FindObjectOfType<SceneContext>();
                    if (sceneContext != null)
                    {
                        var container = sceneContext.Container;

                        var history = container.TryResolve<IHistoryService>();
                        history?.Clear();

                        var stateService = container.TryResolve<IStateService>();
                        if (stateService != null)
                        {
                            var empty = new AppState { Input = string.Empty, History = new() };
                            stateService.SaveAsync(empty).Forget();
                        }

                        var view = Object.FindObjectOfType<CalculatorView>();
                        if (view != null)
                        {
                            view.SetInput(string.Empty);
                            view.ShowOutput(string.Empty);
                            view.ClearHistory();
                        }
                    }
                }
                catch (System.Exception ex)
                {
                    Debug.LogWarning($"[CalculatorTools] Runtime cleanup warning: {ex}");
                }
            }

            EditorUtility.DisplayDialog("Calculator", "History & Saved State cleared.", "OK");
        }
    }
}
#endif