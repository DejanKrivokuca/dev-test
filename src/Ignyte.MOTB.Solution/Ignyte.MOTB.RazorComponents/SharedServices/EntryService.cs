namespace Ignyte.MOTB.RazorComponents.SharedServices
{
    public static class EntryService
    {
        public static string GenerateEntryName(string username, int createdEntriesForUser, string entryWord = "entry")
        {
            var lowerUsername = username.ToLowerInvariant();
            var prefix = lowerUsername.Length >= 2 ? lowerUsername[..2] : lowerUsername;
            var entryNumber = createdEntriesForUser + 1;
            return $"{prefix}-{entryWord}-{entryNumber:D2}";
        }
    }
}
