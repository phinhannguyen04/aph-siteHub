using Yarp.ReverseProxy.Configuration;
using Yarp.ReverseProxy.Transforms;

namespace APH.SiteHub.Gateway;

/// <summary>
/// Single entry point for the browser: serves the built React app from wwwroot and forwards /api and
/// /health to the backend, so the browser only ever talks to one origin (no CORS, backend not exposed).
/// </summary>
public static class GatewayExtensions
{
    private const string BackendCluster = "backend";
    private const string DefaultBackendUrl = "http://backend:3000";
    private const string CacheControl = "Cache-Control";

    public static WebApplicationBuilder AddGateway(this WebApplicationBuilder builder)
    {
        // Same limit as the API itself (1 MiB), so oversized bodies are rejected before they are forwarded.
        builder.WebHost.ConfigureKestrel(server =>
        {
            server.AddServerHeader = false;
            server.Limits.MaxRequestBodySize = 1024 * 1024;
        });

        var backendUrl = builder.Configuration["BACKEND_URL"];
        if (string.IsNullOrWhiteSpace(backendUrl))
        {
            backendUrl = DefaultBackendUrl;
        }

        builder.Services.AddReverseProxy()
            .LoadFromMemory(
                [
                    new RouteConfig { RouteId = "api", ClusterId = BackendCluster, Match = new RouteMatch { Path = "/api/{**catch-all}" } },
                    // Database-backed readiness probe of the API; also what the container healthcheck calls.
                    new RouteConfig { RouteId = "health", ClusterId = BackendCluster, Match = new RouteMatch { Path = "/health" } },
                ],
                [
                    new ClusterConfig
                    {
                        ClusterId = BackendCluster,
                        Destinations = new Dictionary<string, DestinationConfig>
                        {
                            ["primary"] = new() { Address = backendUrl },
                        },
                    },
                ])
            // Keep the browser's Host header (the API sees the address the user typed).
            // X-Forwarded-For/Proto/Host are added by YARP by default.
            .AddTransforms(context => context.AddOriginalHost(true));
        return builder;
    }

    public static WebApplication UseGateway(this WebApplication app)
    {
        // `/` serves index.html (the fallback below only covers deeper client-side routes).
        app.UseDefaultFiles();
        // Hashed build assets never change under the same name, so they can be cached forever.
        app.UseStaticFiles(new StaticFileOptions
        {
            OnPrepareResponse = context =>
            {
                if (context.Context.Request.Path.StartsWithSegments("/assets"))
                {
                    context.Context.Response.Headers[CacheControl] = "public, max-age=31536000, immutable";
                }
                else
                {
                    context.Context.Response.Headers[CacheControl] = "no-cache";
                }
            },
        });
        // Routing must run after the static files: they are skipped once an endpoint (here the fallback)
        // has matched, which would answer /logo.png with index.html.
        app.UseRouting();
        app.MapReverseProxy();
        // Client-side routing: every other path serves the app shell. A missing asset is a real 404.
        app.MapFallbackToFile(
            "{*path:regex(^(?!assets/).*$)}",
            "index.html",
            new StaticFileOptions
            {
                OnPrepareResponse = context => context.Context.Response.Headers[CacheControl] = "no-cache",
            });
        return app;
    }
}
