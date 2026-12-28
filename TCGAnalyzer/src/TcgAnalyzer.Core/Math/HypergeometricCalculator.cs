using System;
using System.Collections.Generic;
using System.Text;

namespace TcgAnalyzer.Core.Math
{
    public static class HypergeometricCalculator
    {
        public static double ProbabilityExact(int population, int successes, int draws, int observed)
        {
            Validate(population, successes, draws);
            if (observed < 0 || observed > draws || observed > successes)
                return 0.0;

            int remainingFailures = population - successes;
            int failuresDrawn = draws - observed;
            if (failuresDrawn < 0 || failuresDrawn > remainingFailures)
                return 0.0;

            double logNumerator = LogChoose(successes, observed) + LogChoose(remainingFailures, failuresDrawn);
            double logDenominator = LogChoose(population, draws);
            return System.Math.Exp(logNumerator - logDenominator);
        }

        public static double ProbabilityAtLeast(int population, int successes, int draws, int minObserved)
        {
            Validate(population, successes, draws);
            if (minObserved <= 0)
                return 1.0;

            int upper = System.Math.Min(draws, successes);
            if (minObserved > upper)
                return 0.0;

            double sum = 0.0;
            for (int k = minObserved; k <= upper; k++)
                sum += ProbabilityExact(population, successes, draws, k);

            return System.Math.Clamp(sum, 0.0, 1.0);
        }

        private static double LogChoose(int n, int k)
        {
            if (k < 0 || k > n)
                return double.NegativeInfinity;
            if (k == 0 || k == n)
                return 0.0;

            k = System.Math.Min(k, n - k);
            double acc = 0.0;
            for (int i = 1; i <= k; i++)
                acc += System.Math.Log(n - k + i) - System.Math.Log(i);

            return acc;
        }

        private static void Validate(int population, int successes, int draws)
        {
            if (population <= 0)
                throw new ArgumentOutOfRangeException(nameof(population), "Population must be positive.");
            if (successes < 0 || successes > population)
                throw new ArgumentOutOfRangeException(nameof(successes), "Successes must be within [0, population].");
            if (draws < 0 || draws > population)
                throw new ArgumentOutOfRangeException(nameof(draws), "Draws must be within [0, population].");
        }

    }
}
