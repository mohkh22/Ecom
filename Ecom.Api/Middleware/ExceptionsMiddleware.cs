using Ecom.Api.Helper;
using Microsoft.Extensions.Caching.Memory;
using System.Text.Json;

namespace Ecom.Api.Middleware
{
    public class ExceptionsMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly IWebHostEnvironment _environment;

        private readonly IMemoryCache _memoryCache;
        private readonly TimeSpan _rateLimitWindow = TimeSpan.FromSeconds(30);
        public ExceptionsMiddleware(RequestDelegate next, IWebHostEnvironment environment, IMemoryCache memoryCache)
        {
            _next = next;
            _environment = environment;
            _memoryCache = memoryCache;
        }

        public async Task InvokeAsync(HttpContext httpContext)
        {
            try
            {
                ApplySecurity(httpContext); 
                if (IsRequestAllowed(httpContext) == false)
                {
                    httpContext.Response.StatusCode = StatusCodes.Status429TooManyRequests; 
                    httpContext.Response.ContentType = "application/json";

                    var response = ResponseAPI.ErrorResponse("Too many requests. Please try again later.", httpContext.Response.StatusCode);
                   await httpContext.Response.WriteAsJsonAsync(response);
                }
                else
                {
                 await _next(httpContext); 
                }
            }
            catch (Exception ex)
            {

                httpContext.Response.StatusCode = StatusCodes.Status500InternalServerError; 
                httpContext.Response.ContentType = "application/json";

                var response = _environment.IsDevelopment() ?
                    ResponseAPI.ErrorResponse(ex.Message, httpContext.Response.StatusCode, ex.StackTrace) :
                    ResponseAPI.ErrorResponse(ex.Message, httpContext.Response.StatusCode);

                var json = JsonSerializer.Serialize(response); 

                await httpContext.Response.WriteAsync(json);
            }
        }

        private bool IsRequestAllowed(HttpContext context)
        {
            var UserIp = context.Connection.RemoteIpAddress?.ToString();

            var cacheKey = $"RateLimit_{UserIp}";
            var dateNow = DateTime.Now;

            var (timesTamp, count) = _memoryCache.GetOrCreate(cacheKey, entry =>
            {
                entry.AbsoluteExpirationRelativeToNow = _rateLimitWindow;
                return (timesTamp:dateNow, count: 0); 
            }); 


            if(dateNow-timesTamp < _rateLimitWindow)
            {
                if (count >= 8)
                {
                    return false; 
                }
                _memoryCache.Set(cacheKey, (timesTamp, count += 1), _rateLimitWindow); 
            }
            else
            {
                _memoryCache.Set(cacheKey, (dateNow, 0), _rateLimitWindow);
            }


            return true; 
        }
    
    
        private void ApplySecurity(HttpContext context)
        {
            context.Response.Headers["X-Content-Type-Options"] = "nosniff"; 
            context.Response.Headers["X-XSS-Protection"] = "1; mode=block"; 
            context.Response.Headers["X-Frame-Options"] = "DENY"; 
        }
    
    
    }
}
