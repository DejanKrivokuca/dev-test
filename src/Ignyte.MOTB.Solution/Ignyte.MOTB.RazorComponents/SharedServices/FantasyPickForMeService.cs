using Ignyte.MOTB.DataAccess;

namespace Ignyte.MOTB.RazorComponents.SharedServices
{
    public static class FantasyPickForMeService
    {
        /// <summary>
        /// Adds random elements to an existing list as long as the sum of their FantasyValue does not exceed the salary cap.
        /// </summary>
        public static List<T> AddRandomElementsUpToBudget<T>(
            List<T> allElements,
            List<T> existingSelected,
            decimal fantasySalaryCap) where T : IPickableTeam
        {
            var selected = new List<T>(existingSelected);
            var initialSelectedCount = selected.Count;
            decimal total = selected.Sum(e => e.FantasyValue);

            var remaining = allElements.Except(selected).ToList();

            var rand = new Random();
            bool canAddMore = true;

            AddRandomUpToBudgetCore(fantasySalaryCap, canAddMore, remaining, rand, total, selected);

            if (initialSelectedCount == selected.Count)
            {
                selected.Clear();
                total = 0;
                remaining = allElements.ToList();
                rand = new Random();
                canAddMore = true;
                AddRandomUpToBudgetCore(fantasySalaryCap, canAddMore, remaining, rand, total, selected);
            }

            return selected;
        }

        private static void AddRandomUpToBudgetCore<T>(
            decimal fantasySalaryCap, bool canAddMore, List<T> remaining,
            Random rand, decimal total, List<T> selected) where T : IPickableTeam
        {
            while (canAddMore && remaining.Count > 0)
            {
                var shuffled = remaining.OrderBy(e => rand.Next()).ToList();
                canAddMore = false;

                foreach (var elem in shuffled)
                {
                    if (total + elem.FantasyValue <= fantasySalaryCap)
                    {
                        selected.Add(elem);
                        total += elem.FantasyValue;
                        remaining.Remove(elem);
                        canAddMore = true;
                    }
                }
            }
        }

        /// <summary>
        /// Adds teams respecting an underdog vs favorites percentage split, up to the salary cap.
        /// </summary>
        public static List<T> AddUnderdogVsFavoritesTeamsUpToBudget<T>(
            List<T> teamsAll,
            List<T> teamsExistingSelected,
            decimal fantasySalaryCap,
            int percentageOfFavoritesToBeSelected) where T : IPickableTeam
        {
            if (percentageOfFavoritesToBeSelected is < 0 or > 100)
            {
                throw new ArgumentOutOfRangeException(nameof(percentageOfFavoritesToBeSelected),
                    "Percentage of favorites must be between 0 and 100.");
            }

            var teamsSelected = new List<T>(teamsExistingSelected);
            var initialSelectedCount = teamsSelected.Count;
            decimal total = teamsSelected.Sum(e => e.FantasyValue);

            var teamsRemaining = teamsAll.Except(teamsSelected).ToList();

            var rand = new Random();

            AddUnderdogVsFavoritesCore(teamsAll, teamsSelected, teamsRemaining,
                fantasySalaryCap, rand, total, percentageOfFavoritesToBeSelected);

            // Reset and pick new list of teams if nothing was added
            if (initialSelectedCount == teamsSelected.Count)
            {
                teamsSelected.Clear();
                total = 0;
                teamsRemaining = teamsAll.ToList();
                rand = new Random();
                AddUnderdogVsFavoritesCore(teamsAll, teamsSelected, teamsRemaining,
                    fantasySalaryCap, rand, total, percentageOfFavoritesToBeSelected);
            }

            return teamsSelected;
        }

        private static void AddUnderdogVsFavoritesCore<T>(
            List<T> teamsAll,
            List<T> teamSelected, List<T> teamsRemaining,
            decimal fantasySalaryCap, Random rand,
            decimal total, int favoritesPercentageSelected) where T : IPickableTeam
        {
            var averageSeed = (decimal)teamsAll.Sum(t => t.Seed) / teamsAll.Count;
            bool canAddMore = true;

            while (canAddMore && teamsRemaining.Count > 0)
            {
                decimal favoritesPercentage = CalculateFavoritesPercentage(teamSelected, averageSeed);

                var selectFromFavorites = ShouldSelectFromFavorites(favoritesPercentage, favoritesPercentageSelected);

                var teamsAvailable = selectFromFavorites
                    ? teamsRemaining.Where(t => t.Seed <= averageSeed)
                    : teamsRemaining.Where(t => t.Seed >= averageSeed);
                // Remove teams that are over budget
                teamsAvailable = teamsAvailable.Where(t => total + t.FantasyValue <= fantasySalaryCap).ToList();
                // Fallback: if no teams in the desired category, try all remaining affordable teams
                if (!teamsAvailable.Any())
                {
                    teamsAvailable = teamsRemaining.Where(t => total + t.FantasyValue <= fantasySalaryCap).ToList();
                }
                // Shuffle the remaining elements
                teamsAvailable = teamsAvailable.OrderBy(e => rand.Next()).ToList();
                var elem = teamsAvailable.FirstOrDefault();
                canAddMore = false;
                if (elem != null)
                {
                    teamSelected.Add(elem);
                    total += elem.FantasyValue;
                    teamsRemaining.Remove(elem);
                    canAddMore = true;
                }
            }
        }

        public static bool ShouldSelectFromFavorites(decimal currentFavoritesPercentage, int targetFavoritesPercentage)
        {
            if (targetFavoritesPercentage == 0) return false;
            if (targetFavoritesPercentage == 100) return true;
            return currentFavoritesPercentage < targetFavoritesPercentage;
        }

        public static decimal CalculateFavoritesPercentage<T>(List<T> teamSelected, decimal averageSeed) where T : IPickableTeam
        {
            if (teamSelected.Count == 0) return 0;
            var favoritesCount = teamSelected.Count(t => t.Seed <= averageSeed);
            return (decimal)favoritesCount / teamSelected.Count * 100;
        }
    }
}
