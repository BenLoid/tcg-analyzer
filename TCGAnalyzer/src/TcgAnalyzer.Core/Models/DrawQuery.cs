namespace TcgAnalyzer.Core.Models;

public enum DrawComparisonMode
{
    AtLeast,
    Exact
}

public sealed record DrawQuery
{
    public DrawQuery(
        string cardId,
        int draws,
        int targetCopies,
        DrawComparisonMode comparisonMode = DrawComparisonMode.AtLeast)
    {
        if (string.IsNullOrWhiteSpace(cardId))
            throw new ArgumentException("Card ID cannot be empty.", nameof(cardId));

        if (draws < 0)
            throw new ArgumentOutOfRangeException(nameof(draws), "Draws cannot be negative.");

        if (targetCopies < 0)
            throw new ArgumentOutOfRangeException(nameof(targetCopies), "Target copies cannot be negative.");

        CardId = cardId.Trim();
        Draws = draws;
        TargetCopies = targetCopies;
        ComparisonMode = comparisonMode;
    }

    public string CardId { get; }

    public int Draws { get; }

    public int TargetCopies { get; }

    public DrawComparisonMode ComparisonMode { get; }
}