using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FitTrack.Services.Templates
{
    /// <summary>
    /// Represents an email template with a subject and HTML body.
    /// </summary>
    /// <param name="Subject">
    /// A string representing the subject of the email.
    /// </param>
    /// <param name="HtmlBody">
    /// A string representing the HTML content of the email body.
    /// </param>
    /// <param name="PlainTextBody"
    /// A string representing the plain text content of the email body.
    /// </param>
    public record EmailTemplate(string Subject, string HtmlBody, string PlainTextBody);
  
}
