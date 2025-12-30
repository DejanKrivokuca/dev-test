using System.Text;

namespace Ignyte.MOTB.RazorComponents.SharedClasses;

/// <summary>
/// Helper class for handling Stripe metadata size limits with maximum compression.
/// Uses compact delimiter format with Base64 GUIDs.
/// Format per pair: "Base64Guid|Base64Guid|MaxEntries|Base64GuidOrEmpty"
/// Stripe limits: 500 chars per value, 50 keys max.
/// </summary>
public static class StripeMetadataHelper
{
    private const int MaxValueLength = 490;
    private const string ChunkCountKey = "UPairs_N";
    private const string ChunkKeyPrefix = "UPairs_";
    private const char PairDelimiter = ';';
    private const char FieldDelimiter = '|';

    /// <summary>
    /// Converts GUID to URL-safe Base64 (22 chars instead of 36)
    /// </summary>
    private static string GuidToBase64(Guid guid)
    {
        return Convert.ToBase64String(guid.ToByteArray())
            .Replace("+", "-")
            .Replace("/", "_")
            .TrimEnd('=');
    }

    /// <summary>
    /// Converts URL-safe Base64 back to GUID
    /// </summary>
    private static Guid Base64ToGuid(string base64)
    {
        var padded = base64.Replace("-", "+").Replace("_", "/");
        switch (padded.Length % 4)
        {
            case 2: padded += "=="; break;
            case 3: padded += "="; break;
        }
        return new Guid(Convert.FromBase64String(padded));
    }

    /// <summary>
    /// Serializes a single pair to compact format.
    /// Format: "t|g|m|e" where t,g,e are Base64 GUIDs, m is int
    /// If e is null/empty, format is "t|g|m"
    /// </summary>
    private static string SerializePair(UnpaidTournamentGameType pair)
    {
        var sb = new StringBuilder();
        sb.Append(GuidToBase64(pair.TournamentKey));
        sb.Append(FieldDelimiter);
        sb.Append(GuidToBase64(pair.GameTypeKey));
        sb.Append(FieldDelimiter);
        sb.Append(pair.MaxEntriesPerPlayer);

        if (pair.ExistingGTTKey.HasValue && pair.ExistingGTTKey.Value != Guid.Empty)
        {
            sb.Append(FieldDelimiter);
            sb.Append(GuidToBase64(pair.ExistingGTTKey.Value));
        }

        return sb.ToString();
    }

    /// <summary>
    /// Deserializes a single pair from compact format
    /// </summary>
    private static UnpaidTournamentGameType DeserializePair(string data)
    {
        var parts = data.Split(FieldDelimiter);
        return new UnpaidTournamentGameType
        {
            TournamentKey = Base64ToGuid(parts[0]),
            GameTypeKey = Base64ToGuid(parts[1]),
            MaxEntriesPerPlayer = int.Parse(parts[2]),
            ExistingGTTKey = parts.Length > 3 && !string.IsNullOrEmpty(parts[3])
                ? Base64ToGuid(parts[3])
                : null
        };
    }

    /// <summary>
    /// Adds unpaid pairs to metadata with automatic chunking.
    /// Uses ultra-compact format: ~50 chars per pair = 8-10 pairs per chunk.
    /// </summary>
    public static void AddUnpaidPairsToMetadata(
        Dictionary<string, string> metadata,
        List<UnpaidTournamentGameType>? unpaidPairs)
    {
        if (unpaidPairs == null || unpaidPairs.Count == 0)
            return;

        // Serialize all pairs to compact format
        var serializedPairs = unpaidPairs.Select(SerializePair).ToList();

        // Try to fit in single chunk first
        var fullData = string.Join(PairDelimiter, serializedPairs);

        if (fullData.Length <= MaxValueLength)
        {
            metadata[ChunkCountKey] = "1";
            metadata[$"{ChunkKeyPrefix}0"] = fullData;
            return;
        }

        // Need chunking - group pairs into chunks that fit
        var chunks = new List<string>();
        var currentChunkPairs = new List<string>();
        var currentLength = 0;

        foreach (var pairStr in serializedPairs)
        {
            var additionalLength = pairStr.Length + (currentChunkPairs.Count > 0 ? 1 : 0); // +1 for delimiter

            if (currentLength + additionalLength > MaxValueLength && currentChunkPairs.Count > 0)
            {
                // Save current chunk
                chunks.Add(string.Join(PairDelimiter, currentChunkPairs));
                currentChunkPairs = new List<string> { pairStr };
                currentLength = pairStr.Length;
            }
            else
            {
                currentChunkPairs.Add(pairStr);
                currentLength += additionalLength;
            }
        }

        // Add final chunk
        if (currentChunkPairs.Count > 0)
        {
            chunks.Add(string.Join(PairDelimiter, currentChunkPairs));
        }

        // Write to metadata
        metadata[ChunkCountKey] = chunks.Count.ToString();
        for (int i = 0; i < chunks.Count; i++)
        {
            metadata[$"{ChunkKeyPrefix}{i}"] = chunks[i];
        }
    }

    /// <summary>
    /// Reads and reassembles unpaid pairs from chunked metadata.
    /// </summary>
    public static List<UnpaidTournamentGameType>? GetUnpaidPairsFromMetadata(
        IDictionary<string, string> metadata)
    {
        if (!metadata.TryGetValue(ChunkCountKey, out var countStr) ||
            !int.TryParse(countStr, out var chunkCount) ||
            chunkCount <= 0)
        {
            return null;
        }

        var allPairs = new List<UnpaidTournamentGameType>();

        for (int i = 0; i < chunkCount; i++)
        {
            var key = $"{ChunkKeyPrefix}{i}";
            if (metadata.TryGetValue(key, out var chunkData) && !string.IsNullOrEmpty(chunkData))
            {
                var pairStrings = chunkData.Split(PairDelimiter);
                foreach (var pairStr in pairStrings)
                {
                    if (!string.IsNullOrEmpty(pairStr))
                    {
                        allPairs.Add(DeserializePair(pairStr));
                    }
                }
            }
        }

        return allPairs.Count > 0 ? allPairs : null;
    }
}
