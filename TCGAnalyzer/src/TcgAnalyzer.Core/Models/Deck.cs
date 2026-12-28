using System.Collections.ObjectModel;

namespace TcgAnalyzer.Core.Models;

public sealed class Deck
{
    private readonly Dictionary<string, int> _cardCounts;

    public Deck(string name, int totalCards, IReadOnlyDictionary<string, int>? cardCounts = null)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("Deck name cannot be empty.", nameof(name));

        if (totalCards <= 0)
            throw new ArgumentOutOfRangeException(nameof(totalCards), "Total deck size must be positive.");

        Name = name.Trim();
        TotalCards = totalCards;

        _cardCounts = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);

        if (cardCounts is not null)
        {
            foreach (var (cardId, count) in cardCounts)
            {
                if (string.IsNullOrWhiteSpace(cardId))
                    throw new ArgumentException("Card ID cannot be empty.", nameof(cardCounts));

                if (count < 0)
                    throw new ArgumentOutOfRangeException(nameof(cardCounts), $"Card '{cardId}' cannot have a negative count.");

                if (count > totalCards)
                    throw new ArgumentOutOfRangeException(nameof(cardCounts), $"Card '{cardId}' count ({count}) exceeds deck size ({totalCards}).");

                string normalizedKey = cardId.Trim();
                int updated = _cardCounts.GetValueOrDefault(normalizedKey) + count;
                if (updated > totalCards)
                    throw new ArgumentOutOfRangeException(nameof(cardCounts), $"Combined count for '{normalizedKey}' exceeds deck size ({totalCards}).");

                _cardCounts[normalizedKey] = updated;
            }
        }

        Cards = new ReadOnlyDictionary<string, int>(_cardCounts);
    }

    public string Name { get; }

    public int TotalCards { get; }

    public IReadOnlyDictionary<string, int> Cards { get; }

    public int AssignedCards
    {
        get
        {
            int sum = 0;
            foreach (int count in _cardCounts.Values)
                sum += count;
            return sum;
        }
    }

    public int UnassignedCards => System.Math.Max(0, TotalCards - AssignedCards);

    public int GetCount(string cardId)
    {
        if (string.IsNullOrWhiteSpace(cardId))
            return 0;

        return _cardCounts.GetValueOrDefault(cardId.Trim());
    }

    public bool ContainsCard(string cardId) => GetCount(cardId) > 0;
}