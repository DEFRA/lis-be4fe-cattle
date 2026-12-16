// <copyright file="EarTagSummary.cs" company="Defra">
// Copyright (c) Defra. All rights reserved.
// </copyright>

namespace Defra.Livestock.Be4Fe.Cattle.Api.Models.Responses;

public sealed class EarTagSummary
{
    public required string Tag { get; init; }

    public required string Status { get; init; }
}
