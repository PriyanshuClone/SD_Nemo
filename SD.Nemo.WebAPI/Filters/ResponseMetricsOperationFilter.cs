namespace SD.Nemo.WebAPI.Filters
{
    using Microsoft.OpenApi.Models;
    using Swashbuckle.AspNetCore.SwaggerGen;
    using System.Collections.Generic;

    public class ResponseMetricsOperationFilter : IOperationFilter
    {
        public void Apply(OpenApiOperation operation, OperationFilterContext context)
        {
            operation.Responses.TryGetValue("200", out OpenApiResponse response);
            response ??= new OpenApiResponse { Description = "Successful response" };

            response.Headers = new Dictionary<string, OpenApiHeader>
        {
            {
                "X-Response-Time-ms",
                new OpenApiHeader
                {
                    Description = "Time taken to process the request (milliseconds)",
                    Schema = new OpenApiSchema { Type = "integer" }
                }
            },
            {
                "X-Response-Size-bytes",
                new OpenApiHeader
                {
                    Description = "Size of the response in bytes",
                    Schema = new OpenApiSchema { Type = "integer" }
                }
            }
        };

            operation.Responses["200"] = response;
        }
    }

}
