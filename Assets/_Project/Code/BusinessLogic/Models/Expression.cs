namespace _Project.Code.BusinessLogic.Models
{
    public class Expression
    {
        public string Raw { get; }
        
        public Expression(string raw)
        {
            Raw = raw?.Trim() ?? string.Empty;
        }
    }
}