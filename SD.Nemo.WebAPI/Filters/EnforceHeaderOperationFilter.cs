namespace SD.Nemo.WebAPI.Filters
{
    using Microsoft.OpenApi.Models;
    using Swashbuckle.AspNetCore.SwaggerGen;
    using System.Collections.Generic;
    public class EnforceHeaderOperationFilter : IOperationFilter
    {
        public void Apply(OpenApiOperation operation, OperationFilterContext context)
        {
            operation.Parameters ??= new List<OpenApiParameter>();

            operation.Parameters.Add(new OpenApiParameter
            {
                Name = "X-Tenant-Schema",  // 🔹 Header name
                In = ParameterLocation.Header,
                Required = true,  // 🔥 Make it mandatory
                Description = "Custom required header with a default value",
                Schema = new OpenApiSchema
                {
                    Type = "string",
                    Default = new Microsoft.OpenApi.Any.OpenApiString("dbo") // 🎯 Default value
                }
            });
        }
    }

}
