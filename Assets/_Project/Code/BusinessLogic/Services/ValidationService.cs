using System.Text.RegularExpressions;
using _Project.Code.BusinessLogic.Interfaces;

namespace _Project.Code.BusinessLogic.Services
{
    public class ValidationService : IValidationService
    {
        private static readonly Regex ValidPattern = new(@"^[0-9+]+$");

        public bool Validate(string raw)
        {
            if (string.IsNullOrWhiteSpace(raw))
                return false;

            raw = raw.Trim();

            if (!ValidPattern.IsMatch(raw))
                return false;

            if (raw.StartsWith("+") || raw.EndsWith("+"))
                return false;

            if (raw.Contains("++"))
                return false;

            return true;
        }
    }
}