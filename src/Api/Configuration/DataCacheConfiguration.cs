// <copyright file="DataCacheConfiguration.cs" company="Defra">
// Copyright (c) Defra. All rights reserved.
// </copyright>

namespace Defra.Livestock.Be4Fe.Cattle.Api.Configuration;

using Defra.Livestock.Be4Fe.Cattle.Api.Configuration.Options;
using Defra.Livestock.Be4Fe.Cattle.Api.Repositories.Caching;
using Defra.Livestock.Be4Fe.Cattle.Api.Services;

public static class DataCacheConfiguration
{
    public static IServiceCollection ConfigureDataCache(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddOptions<CachingOptions>()
            .Bind(configuration.GetRequiredSection(CachingOptions.SectionName))
            .ValidateDataAnnotations()
            .ValidateOnStart();

        services.AddSingleton<IExternalDataCacheRepository, MongoExternalDataCacheRepository>();
        services.AddSingleton<ICachedDataService, CachedDataService>();

        return services;
    }
}
