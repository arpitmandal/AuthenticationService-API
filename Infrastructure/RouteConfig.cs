namespace AuthenticationAPI.Infrastructure
{
    public static class RouteConfig
    {
        public static IEndpointRouteBuilder MapApplicationEndpoints(
            this IEndpointRouteBuilder endpoints)
        {
            endpoints.MapControllerRoute(
                name: "swagger",
                pattern: "swagger",
                defaults: new { controller = "Swagger", action = "Index" });

            endpoints.MapControllerRoute(
                name: "default",
                pattern: "{controller=Home}/{action=Index}/{id?}");

            endpoints.MapControllerRoute(
                name: "api",
                pattern: "api/{controller=Auth}/{action=Index}/{id?}");

            return endpoints;
        }
    }
}