using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using CleanArchitecture.Infrastructure.Security;

namespace CleanArchitecture.Api.Common.Security
{
    public static class AuthCookieHelper
    {
        public static void SetAuthCookies(
            HttpContext context,
            string refreshToken
        )
        {
            var isHttps = context.Request.IsHttps;

            context.Response.Cookies.Append("refreshToken", refreshToken, new CookieOptions
            {
                HttpOnly = true,
                Secure = isHttps,
                SameSite = SameSiteMode.Lax,
                Path = "/",
                Expires = DateTimeOffset.UtcNow.AddDays(7)
            });

            var csrfToken = CsrfTokenGenerator.Generate();
            
            context.Response.Cookies.Append("XSRF-TOKEN", csrfToken, new CookieOptions
            {
                HttpOnly = false,
                Secure = isHttps,
                SameSite = SameSiteMode.Lax,
                Path = "/",
                Expires = DateTimeOffset.UtcNow.AddDays(7)
            });
        }

        public static void ClearAuthCookies(HttpContext context)
        {
            context.Response.Cookies.Delete("refreshToken", new CookieOptions
            {
                Path = "/"
            });

            context.Response.Cookies.Delete("XSRF-TOKEN", new CookieOptions
            {
                Path = "/"
            });
        }
    }
}