using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using System.Diagnostics;

namespace InterceptorFilter.ActionFilter
{
    public class ResponseHeaderActionFilter : IActionFilter
    {
        private Stopwatch _timer = new Stopwatch();
        public void OnActionExecuting(ActionExecutingContext context)
        {
            _timer.Start();
        }
        public void OnActionExecuted(ActionExecutedContext context)
        {
            Task.Delay(TimeSpan.FromSeconds(1)).GetAwaiter().GetResult();
            _timer.Stop();

            var http = context.HttpContext;

            http.Response.Headers["X-Action-Name"] = context.ActionDescriptor.DisplayName;
            http.Response.Headers["X-HTTP-Method"] = http.Request.Method;
            http.Response.Headers["X-HTTP-Scheme"] = http.Request.Scheme;
            http.Response.Headers["X-Host"] = http.Request.Host.Host;
            http.Response.Headers["X-Port"] = http.Request.Host.Port?.ToString() ?? "Default";
            http.Response.Headers["X-Time-Taken-ms"] = _timer.ElapsedMilliseconds.ToString();
            http.Response.Headers["X-Server-DateTime"] = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");

        }

       
    }
}
