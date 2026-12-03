namespace QueryExtensions;

public static class QueryEndpointExtensions
{
    public static RouteHandlerBuilder
        MapQuery(this IEndpointRouteBuilder endpoints, string pattern, Delegate handler) =>
        endpoints.MapMethods(pattern, [HttpMethods.Query], handler);
}