using Microsoft.AspNetCore.Mvc.Controllers;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;
using Serilog;
using System.ComponentModel.DataAnnotations;
using System.Net;

namespace SD.Nemo.WebAPI.Global_handling
{
    public class ExceptionMiddleware
    {
        private readonly RequestDelegate _next;
      
        public ExceptionMiddleware(RequestDelegate next )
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
            
            string detailedError = exception.Message;
  //Global_handling ---Atul--

            if (exception.InnerException != null)
            {
                detailedError = exception.InnerException.Message;
            }


            object errorResponse = new
            {
                Message = "An unexpected error occurred. Please contact support.",              
                DetailedError = detailedError,
                Controller = controllerName,
                Action = actionName,
                ErrorType = "UnhandledException",
                Source = exception.Source
            };
            
           
                switch (exception)
            {
                //case SqlException sqlEx:
                //    statusCode = HttpStatusCode.InternalServerError;
                //    errorResponse = new { Message = "Database error occurred.", DetailedError = sqlEx.Message, StackTrace = sqlEx.StackTrace ?? "No StackTrace available", Controller = controllerName, Action = actionName, ErrorType = "SqlException", Source = sqlEx.Source };
                //    break;


          
                case SqlException sqlEx:
                    if (sqlEx.Number == 2627) 
                    {
                        statusCode = HttpStatusCode.BadRequest; 
                        errorResponse = new
                        {
                            Message = "Duplicate primary key error.",
                            DetailedError = sqlEx.Message,
                            Controller = controllerName,
                            Action = actionName,
                            ErrorType = "DuplicatePrimaryKey",
                            Source = sqlEx.Source
                        };
                        Log.Error(sqlEx, "Duplicate primary key error in {Controller}/{Action}", controllerName, actionName);
                    }
                    else if (sqlEx.Number == 547) 
                    {
                        statusCode = HttpStatusCode.BadRequest;
                        errorResponse = new
                        {
                            Message = "Invalid Foreign Key provided.",
                            DetailedError = "The referenced key is missing or does not match.",
                            Controller = controllerName,
                            Action = actionName,
                            ErrorType = "ForeignKeyViolation",
                            Source = sqlEx.Source
                        };
                        Log.Error(sqlEx, "Foreign key violation in {Controller}/{Action}", controllerName, actionName);
                    }
                    else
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
                        Log.Error(sqlEx, "Database error in {Controller}/{Action}", controllerName, actionName);
                    }
                    break;

                case DbUpdateException dbEx:
                    statusCode = HttpStatusCode.BadRequest;
                    errorResponse = new { Message = "Error while updating the database.", DetailedError = dbEx.InnerException?.Message ?? dbEx.Message, Controller = controllerName, Action = actionName, ErrorType = "DbUpdateException", Source = dbEx.Source };
                    Log.Error(dbEx, "Database update error in {Controller}/{Action}", controllerName, actionName);
                    break;
                case TimeoutException timeoutEx:
                    statusCode = HttpStatusCode.RequestTimeout;
                    errorResponse = new { Message = "The request timed out. Please try again later.", DetailedError = timeoutEx.Message, Controller = controllerName, Action = actionName, ErrorType = "TimeoutException", Source = timeoutEx.Source };
                    Log.Fatal(timeoutEx, "Timeout error in {Controller}/{Action}", controllerName, actionName);
                    break;
                case ApplicationException appEx:
                    statusCode = HttpStatusCode.BadRequest;
                    errorResponse = new { Message = "Application validation error.", DetailedError = appEx.Message, Controller = controllerName, Action = actionName, ErrorType = "ApplicationException", Source = appEx.Source };
                    Log.Warning(appEx, "Application error in {Controller}/{Action}", controllerName, actionName);
                    break;
                case KeyNotFoundException keyNotFoundEx:
                    statusCode = HttpStatusCode.NotFound;
                    errorResponse = new { Message = "The requested data was not found.", DetailedError = keyNotFoundEx.Message, Controller = controllerName, Action = actionName, ErrorType = "KeyNotFoundException", Source = keyNotFoundEx.Source };
                    
                    break;

                case NullReferenceException nullEx:
                    statusCode = HttpStatusCode.BadRequest;
                    errorResponse = new { Message = "A required data is missing or null.", DetailedError = nullEx.Message, Controller = controllerName, Action = actionName, ErrorType = "NullReferenceException", Source = nullEx.Source };
                    break;


                default:
                    Log.Error(exception, "Unhandled exception in {Controller}/{Action}", controllerName, actionName);
                    break;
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
