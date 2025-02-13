using Application.CustomExceptions;
using System.Globalization;
using System.Net.Mime;
using UserManagementAPI.Infrastructure.Common;

namespace UserManagementAPI.Infrastructure.MiddleWares
{
    public class ExceptionHandlerMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly ILogger _logger;

        public ExceptionHandlerMiddleware(RequestDelegate next, ILoggerFactory loggerFactory)
        {
            _next = next;
            _logger = loggerFactory.CreateLogger<ExceptionHandlerMiddleware>();
        }

        public async Task Invoke(HttpContext context)
        {
            try
            {
                await _next.Invoke(context);
            }
            catch (Exception ex)
            {
                await HandleExceptionAsync(context, ex);
            }
        }

        private async Task HandleExceptionAsync(HttpContext context, Exception ex)
        {
            if (ex is IOException ioex)
            {
                ErrorDetails details = new ErrorDetails()
                {
                    Errors = ioex.Message,
                    StatusCode = StatusCodes.Status500InternalServerError,
                    Message = "Error while reading/writing to Database"
                };

                context.Response.Clear();
                context.Response.ContentType = "application/json";
                context.Response.StatusCode = details.StatusCode;

                await context.Response.WriteAsync(details.ToString());


                _logger.LogError(details.ToString());
            }
            else if (ex is NotFoundException nex)
            {
                ErrorDetails details = new ErrorDetails()
                {
                    Errors = nex.Message,
                    StatusCode = nex.StatusCode,
                    Message = nex.ErrorMessage
                };

                context.Response.Clear();
                context.Response.ContentType = "application/json";
                context.Response.StatusCode = details.StatusCode;

                await context.Response.WriteAsync(details.ToString());
            }
            else
            {
                ErrorDetails details = new ErrorDetails()
                {
                    Errors = ex.Message,
                    StatusCode = StatusCodes.Status500InternalServerError,
                    Message = "Something went wrong"
                };
           
                context.Response.Clear();
                context.Response.ContentType = "application/json";
                context.Response.StatusCode = details.StatusCode;

                await context.Response.WriteAsync(details.ToString());
            }

        }
    }
}
