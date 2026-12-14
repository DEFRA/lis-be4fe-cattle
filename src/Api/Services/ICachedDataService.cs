// <copyright file="ICachedDataService.cs" company="Defra">
// Copyright (c) Defra. All rights reserved.
// </copyright>

namespace Defra.Livestock.Be4Fe.Cattle.Api.Services;

using Defra.Livestock.Be4Fe.Cattle.Api.Models.Responses;

public interface ICachedDataService
{
    Task<CachedLookupResponse<T>?> TryGetCachedAsync<T>(
        string cacheType,
        string cacheKey,
        CancellationToken cancellationToken);

    Task<CachedLookupResponse<T>> StoreAndWrapAsync<T>(
        string cacheType,
        string cacheKey,
        T value,
        string source,
        CancellationToken cancellationToken);
}
