using System;
using _Project.Code.BusinessLogic.Interfaces;
using _Project.Code.BusinessLogic.Models;

namespace _Project.Code.BusinessLogic.Services
{
    public class AdditionCalculator : IAdditionCalculator
    {
        public bool TrySum(ParsedExpression parsed, out long result)
        {
            result = 0;

            try
            {
                checked
                {
                    foreach (var value in parsed.Terms)
                        result += value;
                }

                return true;
            }
            catch (OverflowException)
            {
                return false;
            }
        }
    }
}