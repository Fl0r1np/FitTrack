using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FitTrack.Common.Exceptions
{
    public class CustomValidationException : CustomException
    {
        public CustomValidationException(string message, IEnumerable<string> errors = null) : base(message, errors)
        {
        }

        public CustomValidationException(string message, Exception innerException) : base(message, innerException)
        {
        }
    }
}
