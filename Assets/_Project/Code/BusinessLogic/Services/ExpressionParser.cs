using System.Collections.Generic;
using _Project.Code.BusinessLogic.Interfaces;
using _Project.Code.BusinessLogic.Models;

namespace _Project.Code.BusinessLogic.Services
{
    public class ExpressionParser : IExpressionParser
    {
        public bool TryParse(string raw, out ParsedExpression parsed)
        {
            parsed = null;

            var tokens = raw.Split('+');
            var numbers = new List<long>();

            foreach (var token in tokens)
            {
                if (string.IsNullOrWhiteSpace(token))
                    return false;

                if (!long.TryParse(token, out long value))
                    return false;

                numbers.Add(value);
            }

            parsed = new ParsedExpression(numbers);
            return true;
        }
    }
}