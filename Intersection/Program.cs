using System;

namespace Intersection;

internal class Program
{
    static void Main(string[] args)
    {
        Solution sol = new Solution();

        int rate = 5;
        int[] A = Datas.Sampling(rate);
        int[] B = Datas.Sampling(rate);
        
        int[] resultIntersection = sol.Intersection(A, B);
        Console.WriteLine(
            $"A = {string.Join(",", A)} \n" +
            $"B = {string.Join(",", B)} \n" +
            $"Intersection: {string.Join(',', resultIntersection)} \n"
        );
        
        Console.WriteLine(
            "Worst Case Performance: O(m + n)"
        );
    }
}