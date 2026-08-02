using System;
using System.Collections.Generic;

namespace FitTrack.Common.Exceptions
{
    public class ForbiddenException : CustomException
    {
        public ForbiddenException(string message) : base(message)
        {
        }

        public ForbiddenException(string message, IEnumerable<string> errors = null) : base(message, errors)
        {
        }
    }
}
