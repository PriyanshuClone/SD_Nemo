using Microsoft.AspNetCore.Mvc.Controllers;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Newtonsoft.Json;
using Serilog;
using System.Net;

namespace SD.Nemo.WebAPI.Middlewares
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

            string detailedError = exception.Message;
            //Global_handling ---Atul--

            // If the exception message contains detailed information (from our BL layer), use it
            // Otherwise, check inner exceptions for more details
            if (exception.InnerException != null)
            {
                // If our exception message is generic or short, prefer inner exception details
                // But if our message is detailed (contains "Bulk Employee Insert Failed" or similar), use it
                if (exception.Message.Contains("Bulk Employee Insert Failed") || 
                    exception.Message.Contains("Database error occurred") ||
                    exception.Message.Length > 100)
                {
                    // Use our detailed message, but append inner exception details if helpful
                    var innerMsg = exception.InnerException.Message;
                    if (!exception.Message.Contains(innerMsg) && !string.IsNullOrWhiteSpace(innerMsg))
                    {
                        detailedError = $"{exception.Message}\nInner: {innerMsg}";
                    }
                    else
                    {
                        detailedError = exception.Message;
                    }
                }
                else
                {
                    detailedError = exception.InnerException.Message;
                }
            }


            object errorResponse = new
            {
                Message = "An unexpected error occurred. Please contact support.",
                DetailedError = detailedError,
                Controller = controllerName,
                Action = actionName,
                ErrorType = "UnhandledException",
                exception.Source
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
                            sqlEx.Source
                        };
                        Log.Error(sqlEx, "Duplicate primary key error in {Controller}/{Action}", controllerName, actionName);
                    }
                    else if (sqlEx.Number == 547)
                    {
                        statusCode = HttpStatusCode.BadRequest;
                        errorResponse = new
                        {
                            Message = "This record cannot be deleted because it is still linked to other records.",
                            DetailedError = sqlEx.Message,
                            Controller = controllerName,
                            Action = actionName,
                            ErrorType = "ForeignKeyViolation",
                            sqlEx.Source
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
                            sqlEx.Source
                        };
                        Log.Error(sqlEx, "Database error in {Controller}/{Action}", controllerName, actionName);
                    }
                    break;



                case DbUpdateException dbEx:
                    statusCode = HttpStatusCode.BadRequest;
                    string dbErrorMessage = dbEx.InnerException?.Message ?? dbEx.Message;

                    if (dbErrorMessage.Contains("REFERENCE constraint", StringComparison.OrdinalIgnoreCase) ||
                        dbErrorMessage.Contains("DELETE statement conflicted", StringComparison.OrdinalIgnoreCase))
                    {
                        errorResponse = new
                        {
                            Message = "This record cannot be deleted because it is still linked to other records.",
                            DetailedError = dbErrorMessage,
                            Controller = controllerName,
                            Action = actionName,
                            ErrorType = "ForeignKeyViolation",
                            dbEx.Source
                        };
                        Log.Error(dbEx, "Foreign key violation in {Controller}/{Action}", controllerName, actionName);
                        break;
                    }
                    else
                    {
                        errorResponse = new
                        {
                            Message = "Error while updating the database.",
                            DetailedError = dbErrorMessage,
                            Controller = controllerName,
                            Action = actionName,
                            ErrorType = "DbUpdateException",
                            dbEx.Source
                        };
                        Log.Error(dbEx, "Database update error in {Controller}/{Action}", controllerName, actionName);
                        break;
                    }




                //case DbUpdateException dbEx:
                //    statusCode = HttpStatusCode.BadRequest;
                //    errorResponse = new { Message = "Error while updating the database.", DetailedError = dbEx.InnerException?.Message ?? dbEx.Message, Controller = controllerName, Action = actionName, ErrorType = "DbUpdateException", dbEx.Source };
                //    Log.Error(dbEx, "Database update error in {Controller}/{Action}", controllerName, actionName);
                //    break;


                case TimeoutException timeoutEx:
                    statusCode = HttpStatusCode.RequestTimeout;
                    errorResponse = new { Message = "The request timed out. Please try again later.", DetailedError = timeoutEx.Message, Controller = controllerName, Action = actionName, ErrorType = "TimeoutException", timeoutEx.Source };
                    Log.Fatal(timeoutEx, "Timeout error in {Controller}/{Action}", controllerName, actionName);
                    break;
                case ApplicationException appEx:
                    statusCode = HttpStatusCode.BadRequest;
                    errorResponse = new { Message = "Application validation error.", DetailedError = appEx.Message, Controller = controllerName, Action = actionName, ErrorType = "ApplicationException", appEx.Source };
                    Log.Warning(appEx, "Application error in {Controller}/{Action}", controllerName, actionName);
                    break;
                case KeyNotFoundException keyNotFoundEx:
                    statusCode = HttpStatusCode.NotFound;
                    errorResponse = new { Message = "The requested data was not found.", DetailedError = keyNotFoundEx.Message, Controller = controllerName, Action = actionName, ErrorType = "KeyNotFoundException", keyNotFoundEx.Source };

                    break;

                case NullReferenceException nullEx:
                    statusCode = HttpStatusCode.BadRequest;
                    errorResponse = new { Message = "A required data is missing or null.", DetailedError = nullEx.Message, Controller = controllerName, Action = actionName, ErrorType = "NullReferenceException", nullEx.Source };
                    break;


                default:
                    // Check if this is a wrapped DbUpdateException
                    var dbUpdateEx = exception.InnerException as DbUpdateException;
                    if (dbUpdateEx != null)
                    {
                        statusCode = HttpStatusCode.BadRequest;
                        string wrappedDbErrorMessage = dbUpdateEx.InnerException?.Message ?? dbUpdateEx.Message;
                        
                        // Use our detailed message if available, otherwise use the DbUpdateException message
                        if (exception.Message.Contains("Bulk Employee Insert Failed") || 
                            exception.Message.Contains("Database error occurred"))
                        {
                            detailedError = exception.Message;
                        }
                        else
                        {
                            detailedError = wrappedDbErrorMessage;
                        }
                        
                        errorResponse = new
                        {
                            Message = "Error while updating the database.",
                            DetailedError = detailedError,
                            Controller = controllerName,
                            Action = actionName,
                            ErrorType = "DbUpdateException",
                            exception.Source
                        };
                        Log.Error(dbUpdateEx, "Database update error in {Controller}/{Action}", controllerName, actionName);
                    }
                    else
                    {
                        Log.Error(exception, "Unhandled exception in {Controller}/{Action}", controllerName, actionName);
                    }
                    break;
            }

            context.Response.StatusCode = (int)statusCode;

            var result = JsonConvert.SerializeObject(new
            {
                context.Response.StatusCode,
                Error = errorResponse
            });

            await context.Response.WriteAsync(result);
        }



    }
}
