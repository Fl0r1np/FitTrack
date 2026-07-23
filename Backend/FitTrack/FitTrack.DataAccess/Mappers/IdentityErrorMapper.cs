using Microsoft.AspNetCore.Identity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FitTrack.DataAccess.Mappers
{
    public static class IdentityErrorMapper
    {

        public static string ToUserFriendlyMessage(IdentityError error)
        {
            return error.Code switch
            {
                // Email / Username 
                "DuplicateEmail" => "An account with this email address already exists.",
                "DuplicateUserName" => "An account with this email address already exists.",
                "InvalidEmail" => "The email address format is invalid.",
                "InvalidUserName" => "The email address contains invalid characters.",
                // Password 
                "PasswordTooShort" => "Password must be at least 6 characters long.",
                "PasswordRequiresDigit" => "Password must contain at least one number (0-9).",
                "PasswordRequiresLower" => "Password must contain at least one lowercase letter.",
                "PasswordRequiresUpper" => "Password must contain at least one uppercase letter.",
                "PasswordRequiresNonAlphanumeric" => "Password must contain at least one special character (e.g. !@#$%).",
                "PasswordRequiresUniqueChars" => "Password must contain more unique characters.",
                "PasswordMismatch" => "The current password is incorrect.",
                // Fallback — unknown codes use Identity's default message 
                // This ensures you never silently swallow an unmapped error.
                _ => error.Description
            };
        }

    }
}
