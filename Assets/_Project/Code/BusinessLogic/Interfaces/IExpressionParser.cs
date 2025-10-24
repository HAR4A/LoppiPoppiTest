using _Project.Code.BusinessLogic.Models;

namespace _Project.Code.BusinessLogic.Interfaces
{
    public interface IExpressionParser
    {
        bool TryParse(string raw, out ParsedExpression parsed);
    }
}