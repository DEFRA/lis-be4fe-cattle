// <copyright file="TestInitialization.cs" company="Defra">
// Copyright (c) Defra. All rights reserved.
// </copyright>

namespace Defra.Livestock.Be4Fe.Cattle.Api.Tests;

using System.Runtime.CompilerServices;
using Defra.Livestock.Sdk.Storage.Mongo;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

internal static class TestInitialization
{
    [ModuleInitializer]
    internal static void Initialize()
    {
        // BSON class maps are cached on first use. Register the production conventions
        // before any test can create a map, even without starting the application.
        var configuration = new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["Mongo:DatabaseUri"] = "mongodb://localhost",
                ["Mongo:DatabaseName"] = "be4fe-cattle-tests",
            })
            .Build();

        new ServiceCollection().AddMongoDatabase(configuration);
    }
}
