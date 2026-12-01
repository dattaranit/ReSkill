using System.Reflection;
using Microsoft.AspNetCore.Authorization;
using Microsoft.OpenApi;
using Swashbuckle.AspNetCore.SwaggerGen;

namespace Api.Security;

public class AuthorizeOperationFilter : IOperationFilter
{
    public void Apply(OpenApiOperation operation, OperationFilterContext context)
    {
        var method = context.MethodInfo;
        var controller = method.DeclaringType;
        var allowsAnonymous = method.GetCustomAttribute<AllowAnonymousAttribute>() is not null ||
                              controller?.GetCustomAttribute<AllowAnonymousAttribute>() is not null;
        var requiresAuthorization = method.GetCustomAttribute<AuthorizeAttribute>() is not null ||
                                    controller?.GetCustomAttribute<AuthorizeAttribute>() is not null;
        if (!requiresAuthorization || allowsAnonymous) return;

        operation.Security ??= [];
        operation.Security.Add(new OpenApiSecurityRequirement
        {
            [new OpenApiSecuritySchemeReference("Bearer", context.Document)] = []
        });
    }
}
