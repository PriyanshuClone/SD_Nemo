using SD.Nemo.DAL.Data;

namespace SD.Nemo.WebAPI.Middlewares
{
    public class TenantResolutionMiddleware
    {
        private readonly RequestDelegate _next;

        public TenantResolutionMiddleware(RequestDelegate next)
        {
            _next = next;
        }

        public async Task Invoke(HttpContext context, ITenantProvider tenantProvider)
        {
            // Example: Extract tenant from a header (you can change this logic)
            string? tenantSchema = context.Request.Headers["X-Tenant-Schema"];

            if (string.IsNullOrEmpty(tenantSchema))
            {
                context.Response.StatusCode = 400; // Bad Request
                await context.Response.WriteAsync("Tenant header missing.");
                return;
            }

            // Store tenant in HttpContext
            context.Items["TenantSchema"] = tenantSchema;
            tenantProvider.SetCurrentTenant(tenantSchema);

            await _next(context);
        }
    }

}
