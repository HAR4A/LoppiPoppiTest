using _Project.Code.BusinessLogic.Interfaces;
using _Project.Code.BusinessLogic.Models;

namespace _Project.Code.ApplicationLogic.UseCases
{
    public class ComputeUseCase
    {
        private readonly IValidationService _validation;
        private readonly IExpressionParser _parser;
        private readonly IAdditionCalculator _calculator;

        public ComputeUseCase(
            IValidationService validation,
            IExpressionParser parser,
            IAdditionCalculator calculator)
        {
            _validation = validation;
            _parser = parser;
            _calculator = calculator;
        }

        public CalculateResult Execute(string input)
        {
            if (!_validation.Validate(input))
                return CalculateResult.Error();

            if (!_parser.TryParse(input, out var parsed))
                return CalculateResult.Error();

            if (!_calculator.TrySum(parsed, out var result))
                return CalculateResult.Error();

            return CalculateResult.Success(result);
        }
    }
}