using System;

namespace MinSubLength;
class Program
{
    static void Main(string[] args)
    {
        Solution sol = new Solution();

        int[] nums = new[] { 8, 1, 6, 15, 3, 16, 5, 7, 14, 30, 12 };
        int sum = 60;
        Console.WriteLine(sol.MinSubLength(nums, sum));
    }
}