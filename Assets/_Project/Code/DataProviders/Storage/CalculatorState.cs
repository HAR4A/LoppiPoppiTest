using System.Collections.Generic;
using _Project.Code.BusinessLogic.Models;

namespace _Project.Code.DataProviders.Storage
{
    public class CalculatorState
    {
        public string Input { get; set; } = string.Empty;
        public List<HistoryEntry> History { get; set; } = new();
    }
}