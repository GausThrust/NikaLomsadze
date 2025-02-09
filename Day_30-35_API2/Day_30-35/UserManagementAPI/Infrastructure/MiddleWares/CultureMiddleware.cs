using System.Globalization;

namespace UserManagementAPI.Infrastructure.MiddleWares
{
    public class CultureMiddleware
    {
        private readonly RequestDelegate _next;

        public CultureMiddleware(RequestDelegate next)
        {
            _next = next;
        }

        public async Task Invoke(HttpContext context)
        {
            var culture = context.Request.Headers["Accept-Language"].ToString();
            if (!string.IsNullOrEmpty(culture) && (culture == "en-US" || culture == "ka-GE"))
            {
                var ci = new CultureInfo(culture);
                CultureInfo.CurrentCulture = ci;
                CultureInfo.CurrentUICulture = ci;
            }
            else
            {
                var ci = new CultureInfo("en-US");
                CultureInfo.CurrentCulture = ci;
                CultureInfo.CurrentUICulture = ci;
            }

            await _next(context);
        }
    }
}
