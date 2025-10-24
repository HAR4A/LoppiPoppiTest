namespace _Project.Code.BusinessLogic.Models
{
    public class CalculateResult
    {
        public bool IsSuccess { get; }
        public long Value { get; }
        public string ErrorMessage { get; }
        public static CalculateResult Success(long value) => new(true, value, string.Empty);
        public static CalculateResult Error() => new(false, 0, "Please check your expression");

        private CalculateResult(bool isSuccess, long value, string errorMessage)
        {
            IsSuccess = isSuccess;
            Value = value;
            ErrorMessage = errorMessage;
        }
    }
}