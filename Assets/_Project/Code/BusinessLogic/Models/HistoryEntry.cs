using System;

namespace _Project.Code.BusinessLogic.Models
{
    public class HistoryEntry
    {
        public string Input { get; }
        public string Output { get; }
        public bool IsError { get; }
        public DateTime Timestamp { get; }

        public HistoryEntry(string input, string output, bool isError)
        {
            Input = input;
            Output = output;
            IsError = isError;
            Timestamp = DateTime.Now;
        }
    }
}