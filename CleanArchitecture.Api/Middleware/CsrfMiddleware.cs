using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Text.Json;
using System.Threading.Tasks;
using CleanArchitecture.Api.Attributes;
using CleanArchitecture.Application.Common;

namespace CleanArchitecture.Api.Middleware
{
    public class CsrfMiddleware
    {
         private readonly RequestDelegate _next;
        public CsrfMiddleware(RequestDelegate next)
        {
            _next = next;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            var endpoint = context.GetEndpoint();

            // ❌ endpoint ไม่ได้ติด attribute → ข้าม
            if (endpoint == null ||
                endpoint.Metadata.GetMetadata<ValidateCsrfAttribute>() == null)
            {
                await _next(context);
                return;
            }

            // ✅ ตรวจเฉพาะ method ที่เปลี่ยน state
            if (context.Request.Method != HttpMethods.Post &&
                context.Request.Method != HttpMethods.Put &&
                context.Request.Method != HttpMethods.Delete)
            {
                await _next(context);
                return;
            }

            // ✅ อ่านและ decode cookie
            var csrfCookie = context.Request.Cookies["XSRF-TOKEN"];
            if (!string.IsNullOrEmpty(csrfCookie))
            {
                csrfCookie = Uri.UnescapeDataString(csrfCookie);
            }

            // ✅ อ่านและ decode header (ถ้ามี encoding)
            var csrfHeader = context.Request.Headers["X-CSRF-TOKEN"].ToString();
            if (!string.IsNullOrEmpty(csrfHeader))
            {
                // Decode ถ้ามี % (URL encoded)
                if (csrfHeader.Contains("%"))
                {
                    csrfHeader = Uri.UnescapeDataString(csrfHeader);
                }
            }

            if (string.IsNullOrEmpty(csrfCookie) ||
                string.IsNullOrEmpty(csrfHeader) ||
                csrfCookie != csrfHeader)
            {
                context.Response.StatusCode = (int)HttpStatusCode.Forbidden;
                context.Response.ContentType = "application/json";

                await context.Response.WriteAsync(JsonSerializer.Serialize(ApiResponse<string>.FailureResponse(message: "CSRF validation failed")));
                return;
            }

            await _next(context);
        }
    }
}