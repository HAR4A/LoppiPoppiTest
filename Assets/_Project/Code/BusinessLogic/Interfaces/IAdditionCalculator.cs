using _Project.Code.BusinessLogic.Models;

namespace _Project.Code.BusinessLogic.Interfaces
{
    public interface IAdditionCalculator
    {
        bool TrySum(ParsedExpression parsed, out long result);
    }
}