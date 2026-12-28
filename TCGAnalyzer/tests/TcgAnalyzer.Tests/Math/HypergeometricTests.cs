using TcgAnalyzer.Core.Math;
using Xunit;

namespace TcgAnalyzer.Tests.Math;

public sealed class HypergeometricTests
{
    [Fact]
    public void ProbabilityExact_KnownHandCheckedCases_MatchExpected()
    {
        // 60-card deck, 4 copies, 7-card opening hand, exactly 2 copies:
        // C(4,2) * C(56,5) / C(60,7) = 6 * 3589068 / 386206920 ≈ 0.055757...
        double exactTwo = HypergeometricCalculator.ProbabilityExact(60, 4, 7, 2);
        Assert.InRange(exactTwo, 0.05575, 0.05577);

        // 10-card deck, 3 copies, draw 4, exactly 0 copies:
        // C(3,0) * C(7,4) / C(10,4) = 35 / 210 = 1/6
        double exactZero = HypergeometricCalculator.ProbabilityExact(10, 3, 4, 0);
        Assert.Equal(1.0 / 6.0, exactZero, precision: 12);
    }

    [Fact]
    public void Zero_Behaviour()
    {
        Assert.Equal(1.0, HypergeometricCalculator.ProbabilityExact(60, 4, 0, 0));
        Assert.Equal(0.0, HypergeometricCalculator.ProbabilityExact(60, 4, 0, 1));
        Assert.Equal(1.0, HypergeometricCalculator.ProbabilityExact(60, 4, 1, 0));
        Assert.Equal(1.0, HypergeometricCalculator.ProbabilityExact(0, 4, 0, 0));
        Assert.Equal(0.0, HypergeometricCalculator.ProbabilityExact(0, 4, 0, 1));
        Assert.Equal(1.0, HypergeometricCalculator.ProbabilityExact(60, 0, 1, 0));
        Assert.Equal(0.0, HypergeometricCalculator.ProbabilityExact(60, 4, 0, 1));

        Assert.Equal(1.0, HypergeometricCalculator.ProbabilityAtLeast(60, 4, 0, 0));
        Assert.Equal(0.0, HypergeometricCalculator.ProbabilityAtLeast(60, 4, 0, 1));
        Assert.Equal(1.0, HypergeometricCalculator.ProbabilityAtLeast(60, 4, 1, 0));
        Assert.Equal(1.0, HypergeometricCalculator.ProbabilityAtLeast(0, 4, 0, 0));
        Assert.Equal(0.0, HypergeometricCalculator.ProbabilityAtLeast(0, 4, 0, 1));
        Assert.Equal(1.0, HypergeometricCalculator.ProbabilityAtLeast(60, 0, 1, 0));
        Assert.Equal(0.0, HypergeometricCalculator.ProbabilityAtLeast(60, 4, 0, 1));
    }

    [Fact]
    public void ProbabilityExact_ImpossibleOutcomes_ReturnZero()
    {
        // Asking for more copies than exist in the deck
        Assert.Equal(0.0, HypergeometricCalculator.ProbabilityExact(60, 4, 7, 5));

        // Asking for more copies than cards drawn
        Assert.Equal(0.0, HypergeometricCalculator.ProbabilityExact(60, 4, 3, 4));

        // Negative observed count
        Assert.Equal(0.0, HypergeometricCalculator.ProbabilityExact(60, 4, 7, -1));

        // Implied failures needed exceed remaining non-target cards (60 - 4 = 56, draws - 0 = 7 -> ok; 5 - 1 = 4, 7 - 0 = 7 -> impossible)
        Assert.Equal(0.0, HypergeometricCalculator.ProbabilityExact(5, 1, 7, 0));
    }

    [Fact]
    public void ProbabilityExact_PmfSumsToOneAcrossAllValidCounts()
    {
        const int population = 60;
        const int successes = 4;
        const int draws = 9;

        double sum = 0.0;
        for (int k = 0; k <= draws; k++)
        {
            sum += HypergeometricCalculator.ProbabilityExact(population, successes, draws, k);
        }

        Assert.InRange(sum, 0.9999999999, 1.0000000001);
    }

    [Fact]
    public void ProbabilityAtLeast_BoundaryConditions_BehaveAsExpected()
    {
        // minObserved <= 0 is always true
        Assert.Equal(1.0, HypergeometricCalculator.ProbabilityAtLeast(60, 4, 7, 0));
        Assert.Equal(1.0, HypergeometricCalculator.ProbabilityAtLeast(60, 4, 7, -2));

        // minObserved > min(draws, successes) is impossible
        Assert.Equal(0.0, HypergeometricCalculator.ProbabilityAtLeast(60, 4, 3, 4));
        Assert.Equal(0.0, HypergeometricCalculator.ProbabilityAtLeast(60, 2, 7, 3));
    }

    [Fact]
    public void ProbabilityAtLeast_MatchesComplementOfExactZeroForMinOne()
    {
        const int population = 60;
        const int successes = 4;
        const int draws = 9;

        double atLeastOne = HypergeometricCalculator.ProbabilityAtLeast(population, successes, draws, 1);
        double zeroCopies = HypergeometricCalculator.ProbabilityExact(population, successes, draws, 0);

        Assert.Equal(1.0 - zeroCopies, atLeastOne, precision: 12);
    }

    [Fact]
    public void ProbabilityExact_SymmetryBetweenSuccessesAndFailures_Matches()
    {
        // Swapping target/non-target counts while complementing observed/draws should preserve probability
        const int population = 52;
        const int successes = 13;
        const int draws = 8;
        const int observed = 3;

        double original = HypergeometricCalculator.ProbabilityExact(population, successes, draws, observed);
        double mirrored = HypergeometricCalculator.ProbabilityExact(
            population,
            population - successes,
            draws,
            draws - observed);

        Assert.Equal(original, mirrored, precision: 12);
    }

    [Theory]
    [InlineData(0, 0, 0)]
    [InlineData(-10, 2, 5)]
    [InlineData(60, -1, 7)]
    [InlineData(60, 61, 7)]
    [InlineData(60, 4, -1)]
    [InlineData(60, 4, 61)]
    public void Validate_InvalidInputs_ThrowArgumentOutOfRange(int population, int successes, int draws)
    {
        Assert.Throws<ArgumentOutOfRangeException>(() =>
            HypergeometricCalculator.ProbabilityExact(population, successes, draws, 0));

        Assert.Throws<ArgumentOutOfRangeException>(() =>
            HypergeometricCalculator.ProbabilityAtLeast(population, successes, draws, 1));
    }

    [Fact]
    public void ProbabilityAtLeast_AgreesWithSeededMonteCarloSimulation()
    {
        const int population = 60;
        const int successes = 4;
        const int draws = 9;
        const int minObserved = 1;
        const int trials = 200_000;

        double exact = HypergeometricCalculator.ProbabilityAtLeast(population, successes, draws, minObserved);

        var rng = new Random(42);
        int hits = 0;

        // Build a flat deck representation (1 = target card, 0 = other)
        Span<int> deck = stackalloc int[population];
        for (int i = 0; i < population; i++)
            deck[i] = i < successes ? 1 : 0;

        for (int t = 0; t < trials; t++)
        {
            // Partial Fisher-Yates for the first `draws` cards
            for (int i = 0; i < draws; i++)
            {
                int j = rng.Next(i, population);
                (deck[i], deck[j]) = (deck[j], deck[i]);
            }

            int drawnSuccesses = 0;
            for (int i = 0; i < draws; i++)
                drawnSuccesses += deck[i];

            if (drawnSuccesses >= minObserved)
                hits++;
        }

        double simulated = (double)hits / trials;
        Assert.InRange(System.Math.Abs(exact - simulated), 0.0, 0.01);
    }
}