// <copyright file="Program.cs" company="Defra">
// Copyright (c) Defra. All rights reserved.
// </copyright>

namespace Defra.Livestock.Be4Fe.Cattle.Api;

using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using Defra.Livestock.Be4Fe.Cattle.Api.Configuration;
using Defra.Livestock.Be4Fe.Cattle.Api.Endpoints.Cattle;
using Defra.Livestock.Be4Fe.Cattle.Api.Endpoints.Cphs;
using Defra.Livestock.Be4Fe.Cattle.Api.Endpoints.EarTags;
using Defra.Livestock.Be4Fe.Cattle.Api.Endpoints.Health;
using Defra.Livestock.Be4Fe.Cattle.Api.Endpoints.Users;
using Defra.Livestock.Be4Fe.Cattle.Api.MetaData;
using Defra.Livestock.Be4Fe.Cattle.Api.Middleware;
using Defra.Livestock.Be4Fe.Cattle.Api.Utils;
using Defra.Livestock.Be4Fe.Cattle.Api.Utils.Logging;
using Defra.Livestock.Sdk.Storage.Mongo;
using Scalar.AspNetCore;
using Serilog;
using ApiExceptionHandler = Defra.Livestock.Be4Fe.Cattle.Api.Middleware.ApiExceptionHandler;

public class Program
{
    protected Program()
    {
    }

    public static async Task Main(string[] args)
    {
        var app = CreateWebApplication(args);

        await app.RunAsync();
    }

    [ExcludeFromCodeCoverage]
    private static WebApplication CreateWebApplication(string[] args)
    {
        var builder = WebApplication.CreateBuilder(args);

        ConfigureBuilder(builder, builder.Configuration);

        return SetupApplication(builder.Build());
    }

    [ExcludeFromCodeCoverage]
    private static void ConfigureBuilder(
        WebApplicationBuilder builder,
        IConfigurationRoot configuration)
    {
        var services = builder.Services;

        services.AddSingleton(TimeProvider.System);
        services.AddHttpContextAccessor();
        services.AddHealthChecks();
        builder.Host.UseSerilog(CdpLogging.Configuration);
        services.AddProblemDetails();
        services.AddExceptionHandler<ApiExceptionHandler>();
        services.AddTransient<CorrelationIdMiddlewareHandler>();

        services.ConfigureHttpJsonOptions(options =>
        {
            options.SerializerOptions.PropertyNamingPolicy = JsonNamingPolicy.SnakeCaseLower;
            options.SerializerOptions.DictionaryKeyPolicy = JsonNamingPolicy.SnakeCaseLower;
        });

        services.ConfigureHeaderPropagation(configuration);
        services.LoadCustomTrustStoreFromEnvironment();
        services.AddServiceToServiceAuthentication(configuration);
        services.AddValidation();

        services.AddMongoDatabase(configuration);
        services.ConfigureDomainOptions(configuration);
        services.ConfigureDataCache(configuration);
        services.ConfigureStrategies();
        services.ConfigureDomainServices();
        services.ConfigureOpenApi();
    }

    [ExcludeFromCodeCoverage]
    private static WebApplication SetupApplication(WebApplication app)
    {
        app.UseCdpRequestLogging();
        app.UseHeaderPropagation();
        app.UseExceptionHandler();
        app.UseRouting();
        app.UseMiddleware<CorrelationIdMiddlewareHandler>();
        app.UseAuthentication();
        app.UseAuthorization();

        app.MapOpenApi("/openapi/{documentName}.json").WithMetadata(new IgnoreCorrelationIdCheck());
        app.MapScalarApiReference().WithMetadata(new IgnoreCorrelationIdCheck());
        app.MapGet("/openapi", () => Results.Redirect("/openapi/v1.json"))
            .ExcludeFromDescription()
            .WithMetadata(new IgnoreCorrelationIdCheck());

        // Every /api endpoint requires AuthPolicies.ServiceToService and x-cdp-request-id; health and OpenAPI stay
        // anonymous and need no correlation header.
        app.UseHealthEndpoints();
        app.UseCattleEndpoints();
        app.UseCphEndpoints();
        app.UseEarTagEndpoints();
        app.UseUserEndpoints();

        return app;
    }
}
