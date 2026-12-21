using System.ComponentModel.DataAnnotations.Schema;

namespace JobApplication.Domain.Entities
{
    public class SearchHistory
    {
        private SearchHistory()
        {
        }

        internal SearchHistory(
            Guid? userId,
            string searchQuery,
            string? filtersJson,
            int resultsCount,
            DateTime searchedAt)
        {
            UserId = userId;
            SearchQuery = searchQuery;
            FiltersJson = filtersJson;
            ResultsCount = resultsCount;
            SearchedAt = searchedAt;
        }

        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public Guid Id { get; private set; }

        // FK -> ApplicationUser (OnDelete: SetNull, nullable for anonymous search)
        public Guid? UserId { get; private set; }

        public string SearchQuery { get; private set; } = null!;
        public string? FiltersJson { get; private set; }
        public int ResultsCount { get; private set; }
        public DateTime SearchedAt { get; private set; }
    }
}
