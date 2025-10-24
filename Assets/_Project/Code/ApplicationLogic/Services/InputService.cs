using System.Text.RegularExpressions;
using _Project.Code.ApplicationLogic.Interfaces;

namespace _Project.Code.ApplicationLogic.Services
{
    public class InputService : IInputService
    {
        private static readonly Regex Allowed = new(@"^[0-9+]*$");

        public string Filter(string raw)
        {
            if (string.IsNullOrEmpty(raw))
                return string.Empty;
           
            var filtered = string.Empty;
            
            foreach (var c in raw)
            {
                if (char.IsDigit(c) || c == '+')
                    filtered += c;
            }

            return filtered;
        }
    }
}