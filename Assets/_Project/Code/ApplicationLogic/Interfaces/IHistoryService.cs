using System.Collections.Generic;
using _Project.Code.BusinessLogic.Models;

namespace _Project.Code.ApplicationLogic.Interfaces
{
    public interface IHistoryService
    {
        IReadOnlyList<HistoryEntry> All { get; }
        void Add(HistoryEntry entry);
        void Clear();
    }
}