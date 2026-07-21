using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FitTrack.Common.Exceptions
{
    public class AuthRepositoryException : CustomException
    {

        public AuthRepositoryException(string message) : base(message)
        {
        }

        public AuthRepositoryException(string message, IEnumerable<string> errors) : base(message, errors)
        {
        }

        public AuthRepositoryException(string message, Exception innerException) : base(message, innerException)
        {
        }
    }
}
