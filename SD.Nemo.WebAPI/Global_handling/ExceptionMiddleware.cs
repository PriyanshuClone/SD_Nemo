using Microsoft.AspNetCore.Mvc.Controllers;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Newtonsoft.Json;
using System.ComponentModel.DataAnnotations;
using System.Net;

namespace SD.Nemo.WebAPI.Global_handling
{
    public class ExceptionMiddleware
    {
        private readonly RequestDelegate _next;
        public ExceptionMiddleware(RequestDelegate next)
        {
            _next = next;
        }
        public async Task InvokeAsync(HttpContext httpContext)
        {
            try
            {
                await _next(httpContext);
            }
            catch (Exception ex)
            {
                await HandleExceptionAsync(httpContext, ex);
            }
        }

        private async Task HandleExceptionAsync(HttpContext context, Exception exception)
        {
            context.Response.ContentType = "application/json";
            var endpoint = context.GetEndpoint();
            string controllerName = string.Empty;
            string actionName = string.Empty;
            if (endpoint != null)
            {
                var actionDescriptor = endpoint.Metadata.GetMetadata<ControllerActionDescriptor>();
                if (actionDescriptor != null)
                {
                    controllerName = actionDescriptor.ControllerName;
                    actionName = actionDescriptor.ActionName;
                }
            }
            HttpStatusCode statusCode = HttpStatusCode.InternalServerError;
            var errorResponse = new
            {
                Message = "An unexpected error occurred. Please contact support.",
                DetailedError = exception.Message,
                Controller = controllerName,
                Action = actionName,
                ErrorType = "UnhandledException",
                Source = exception.Source
            };

            if (exception is SqlException sqlEx)
            {
                statusCode = HttpStatusCode.InternalServerError;
                errorResponse = new
                {
                    Message = "Database error occurred.",
                    DetailedError = sqlEx.Message,
                    Controller = controllerName,
                    Action = actionName,
                    ErrorType = "SqlException",
                    Source = sqlEx.Source
                };
            }
            else if (exception is DbUpdateException dbEx)
            {
                statusCode = HttpStatusCode.BadRequest;
                errorResponse = new
                {
                    Message = "Error while updating the database.",
                    DetailedError = dbEx.InnerException?.Message ?? dbEx.Message,
                    Controller = controllerName,
                    Action = actionName,
                    ErrorType = "DbUpdateException",
                    Source = dbEx.Source
                };
            }

            if (exception is TimeoutException timeoutEx)
            {
                statusCode = HttpStatusCode.RequestTimeout;
                errorResponse = new
                {
                    Message = "The request timed out. Please try again later.",
                    DetailedError = timeoutEx.Message,
                    Controller = controllerName,
                    Action = actionName,
                    ErrorType = "TimeoutException",
                    Source = timeoutEx.Source
                };
            }
            else if (exception is ApplicationException appEx)
            {
                statusCode = HttpStatusCode.BadRequest;
                errorResponse = new
                {
                    Message = "Application validation error.",
                    DetailedError = appEx.Message,
                    Controller = controllerName,
                    Action = actionName,
                    ErrorType = "ApplicationException",
                    Source = appEx.Source
                };
            }



            context.Response.StatusCode = (int)statusCode;

            var result = JsonConvert.SerializeObject(new
            {
                StatusCode = context.Response.StatusCode,
                Error = errorResponse
            });

            await context.Response.WriteAsync(result);
        }
    }
}
