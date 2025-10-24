using System;
using _Project.Code.BusinessLogic.Models;

namespace _Project.Code.UILayer.Views.Interfaces
{
    public interface ICalculatorView
    {
        event Action<string> OnInputChanged;
        event Action OnResultClicked;

        void SetInput(string text);
        void ShowOutput(string text);
        void AppendHistory(HistoryEntry entry);
    }
}