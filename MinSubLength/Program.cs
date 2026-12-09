using System;

namespace MinSubLength;
class Program
{
    static void Main(string[] args)
    {
        Solution sol = new Solution();

        int[] nums = new[] { 9, 8, 1, 4, 9, 5, 1, 2 };
        int sum = 11;
        Console.WriteLine(sol.MinSubLength(nums, sum));
    }
}