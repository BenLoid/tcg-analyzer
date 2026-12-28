namespace TcgAnalyzer.Core.Models;

public sealed record DrawProbabilityResult(
    string DeckName,
    DrawQuery Query,
    int Population,
    int SuccessesInDeck,
    double ExactProbability,
    double? SimulatedProbability = null,
    int? SimulationTrials = null,
    int? SimulationSeed = null,
    double? MarginOfError95 = null)
{
    public double? AbsoluteDifference =>
        SimulatedProbability.HasValue
            ? System.Math.Abs(ExactProbability - SimulatedProbability.Value)
            : null;
}