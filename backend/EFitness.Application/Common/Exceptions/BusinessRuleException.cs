using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EFitness.Application.Common.Exceptions
{
    public sealed class BusinessRuleException : Exception
    {
        public string Code { get; }

        public BusinessRuleException(string code, string message)
            : base(message)
        {
            Code = code;
        }

        public BusinessRuleException(string code, string message, Exception? innerException)
            : base(message, innerException)
        {
            Code = code;
        }
    }
}
