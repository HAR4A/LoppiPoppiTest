using System.Collections.Generic;
using _Project.Code.ApplicationLogic.Interfaces;
using _Project.Code.BusinessLogic.Models;

namespace _Project.Code.ApplicationLogic.Services
{
    public class HistoryService : IHistoryService
    {
        private readonly List<HistoryEntry> _history = new();
        public IReadOnlyList<HistoryEntry> All => _history;
        public void Add(HistoryEntry entry) => _history.Add(entry);
        public void Clear() => _history.Clear();
    }
}