using System;
using System.Collections.Generic;
using System.Linq;

namespace Labb3_NET22.Core
{
    public static class QuizEngine
    {
        public static IEnumerable<int> ShuffleIndexes(int count, Random rng)
        {
            var a = Enumerable.Range(0, count).ToArray();
            for (int i = a.Length - 1; i > 0; i--) { int j = rng.Next(i + 1); (a[i], a[j]) = (a[j], a[i]); }
            return a;
        }
        public static (int correct, double percent) Score(int correct, int answered)
            => (correct, answered == 0 ? 0 : Math.Round(correct * 100.0 / answered, 1));
    }
}