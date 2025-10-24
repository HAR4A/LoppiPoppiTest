using System.Collections.Generic;
using _Project.Code.BusinessLogic.Models;

namespace _Project.Code.ApplicationContracts
{
    public class AppState
    {
        public string Input { get; set; } = string.Empty;
        public List<HistoryEntry> History { get; set; } = new();
    }
}