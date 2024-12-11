using System.Web.Http.ExceptionHandling;

namespace SD.Nemo.WebAPI.Execptionhandler
{
    public class GlobalException : IExceptionHandler
    {
        public Task HandleAsync(ExceptionHandlerContext context, CancellationToken cancellationToken)
        {
           return Task.CompletedTask;
        }
    }
}
