using FitTrack.Common.Exceptions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FitTrack.Common.Exceptions
{
    public class SmtpEmailSenderException : CustomException
    {
        public SmtpEmailSenderException(string message) : base(message)
        {
        }
        public SmtpEmailSenderException(string message, IEnumerable<string> errors = null) : base(message, errors)
        {
        }

        public SmtpEmailSenderException(string message, Exception innerException) : base(message, innerException)
        {
        }
    }


}

     