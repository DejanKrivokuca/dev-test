namespace Ignyte.MOTB.DataAccess.OfficialTournamentToGameTypes;

/// <summary>
/// Lightweight cache-only projection of OfficialTournamentToGameType.
/// Carries only the fields actually consumed by lookup callers (Key, Prizepool).
/// </summary>
public readonly record struct OfficialTournamentToGameTypeLookupEntry(Guid Key, decimal Prizepool);
