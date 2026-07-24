using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FitTrack.Common.Exceptions
{
    public class UserRepositoryException : CustomException
    {
        public UserRepositoryException(string message) : base(message)
        {
        }

        public UserRepositoryException(string message, IEnumerable<string> errors = null) : base(message, errors)
        {
        }

        public UserRepositoryException(string message, Exception innerException) : base(message, innerException)
        {
        }
    }
}
