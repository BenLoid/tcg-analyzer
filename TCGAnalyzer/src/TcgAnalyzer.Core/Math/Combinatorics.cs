namespace TcgAnalyzer.Core.Math;

public static class Combinatorics
{
    public static double LogChoose(int n, int k)
    {
        if (n < 0 || k < 0 || k > n)
            return double.NegativeInfinity;

        if (k == 0 || k == n)
            return 0.0;

        k = System.Math.Min(k, n - k);

        double logResult = 0.0;
        for (int i = 1; i <= k; i++)
        {
            logResult += System.Math.Log(n - k + i) - System.Math.Log(i);
        }

        return logResult;
    }
}