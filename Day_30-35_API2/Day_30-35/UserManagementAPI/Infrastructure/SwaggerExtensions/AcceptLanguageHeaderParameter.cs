using Microsoft.AspNetCore.Hosting;
using Microsoft.OpenApi.Any;
using Microsoft.OpenApi.Models;
using Swashbuckle.AspNetCore.SwaggerGen;

namespace UserManagementAPI.Infrastructure.SwaggerExtensions
{
    public class AcceptLanguageHeaderParameter : IOperationFilter
    {
        public void Apply(OpenApiOperation operation, OperationFilterContext context)
        {
            var parameter = new OpenApiParameter
            {
                Name = "Accept-Language",
                In = ParameterLocation.Header,
                Description = "Language preference for the response.",
                Required = true,
                Schema = new OpenApiSchema
                {
                    Type = "string",
                    Default = new OpenApiString("en-US"),
                    Enum = new List<IOpenApiAny>
                        {
                        new OpenApiString("en-US"),
                        new OpenApiString("ka-GE")
                        }
                }
            };
            operation.Parameters.Add(parameter);
        }
    }
}
