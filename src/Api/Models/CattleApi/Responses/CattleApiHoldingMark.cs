// <copyright file="CattleApiHoldingMark.cs" company="Defra">
// Copyright (c) Defra. All rights reserved.
// </copyright>

namespace Defra.Livestock.Be4Fe.Cattle.Api.Models.CattleApi.Responses;

public sealed record CattleApiHoldingMark(
    string? Mark,
    DateTimeOffset? StartDate,
    DateTimeOffset? EndDate,
    IReadOnlyList<string>? Species);
