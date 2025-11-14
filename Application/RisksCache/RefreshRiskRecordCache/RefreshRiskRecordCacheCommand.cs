using Application.Abstractions.Messaging;
using Domain.RiskTypes;

namespace Application.RisksCache.RefreshRiskRecordCache;

public sealed record RefreshRiskRecordCacheCommand(RiskType type) : ICommand;
