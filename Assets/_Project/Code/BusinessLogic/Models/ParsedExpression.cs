using System.Collections.Generic;

namespace _Project.Code.BusinessLogic.Models
{
    public class ParsedExpression
    {
        public IReadOnlyList<long> Terms { get; }

        public ParsedExpression(IReadOnlyList<long> terms)
        {
            Terms = terms;
        }
    }
}