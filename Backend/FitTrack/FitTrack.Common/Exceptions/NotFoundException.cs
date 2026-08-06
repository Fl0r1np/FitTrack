using System;
using System.Collections.Generic;

namespace FitTrack.Common.Exceptions
{
    public class NotFoundException : CustomException
    {
        public NotFoundException(string message) : base(message)
        {
        }

        public NotFoundException(string message, IEnumerable<string> errors = null) : base(message, errors)
        {
        }
    }
}
