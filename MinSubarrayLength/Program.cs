using System;

namespace MinSubarrayLength;
class Program
{
    static void Main(string[] args)
    {
        Solution sol = new Solution();

        int[] nums = new[] { 1, 2 };
        Console.WriteLine(sol.MinSubarrayLength(nums, 2));
    }
}