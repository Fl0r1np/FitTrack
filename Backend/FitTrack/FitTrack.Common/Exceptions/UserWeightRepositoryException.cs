using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FitTrack.Common.Exceptions
{
    public class UserWeightRepositoryException : CustomException
    {
        public UserWeightRepositoryException(string message) : base(message)
        {
        }

        public UserWeightRepositoryException(string message, IEnumerable<string> errors = null) : base(message, errors)
        {
        }

        public UserWeightRepositoryException(string message, Exception innerException) : base(message, innerException)
        {
        }
    }
}
