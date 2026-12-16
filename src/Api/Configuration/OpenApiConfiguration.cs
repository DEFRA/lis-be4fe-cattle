// <copyright file="OpenApiConfiguration.cs" company="Defra">
// Copyright (c) Defra. All rights reserved.
// </copyright>

namespace Defra.Livestock.Be4Fe.Cattle.Api.Configuration;

using System.Diagnostics.CodeAnalysis;
using Defra.Livestock.Be4Fe.Cattle.Api.Middleware;
using Microsoft.OpenApi;

public static class OpenApiConfiguration
{
    [ExcludeFromCodeCoverage]
    public static IServiceCollection ConfigureOpenApi(this IServiceCollection services)
    {
        services.AddOpenApi(options =>
        {
            options.AddDocumentTransformer((document, _, _) =>
            {
                document.Info = new OpenApiInfo
                {
                    Title = "Cattle BE4FE API",
                    Version = "v1",
                    Description =
                        "BE4FE API for cattle lookups, including cached cattle detail and ear-tag lookups. Holding, cattle list, and user lookups are not cached.",
                };

                return Task.CompletedTask;
            });

            options.AddApiKeySecurity();
            options.AddCorrelationIdHeader();
        });

        return services;
    }
}
