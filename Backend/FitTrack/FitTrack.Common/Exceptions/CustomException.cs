using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FitTrack.Common.Exceptions
{
    public abstract class CustomException : Exception
    {
        public IEnumerable<string> Errors { get; }

        protected CustomException(string message)
            : base(message)
        {
            Errors = Array.Empty<string>();
        }

        protected CustomException(string message, IEnumerable<string> errors = null)
            : base(message)
        {
            Errors = errors ?? Array.Empty<string>();
        }
        
        protected CustomException(string message, Exception innerException)
            : base(message, innerException)
        {
            Errors = Array.Empty<string>();
        }
    }
}
