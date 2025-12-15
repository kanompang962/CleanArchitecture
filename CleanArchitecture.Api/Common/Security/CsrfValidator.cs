using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace CleanArchitecture.Api.Common.Security
{
    public class CsrfValidator
    {
        public static bool IsValid(HttpRequest request)
        {
            var csrfCookie = request.Cookies["XSRF-TOKEN"];
            var csrfHeader = request.Headers["X-CSRF-TOKEN"].ToString();

            return !string.IsNullOrEmpty(csrfCookie)
                && csrfCookie == csrfHeader;
        }
    }
}