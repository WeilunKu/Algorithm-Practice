using System;

namespace Min_Max_Sum;

class Program
{
    static void Main(string[] args)
    {
        Solution sol = new Solution();
        
        int[] nums = new int[] {2, 2, 7, 3, 10, 6, 1, -5, -12, 46, -11};
        int size = 3;
        
        Console.WriteLine($"max consecutive sum = {sol.MaxConsecutiveSum(nums, size)}");
        Console.WriteLine($"min consecutive sum = {sol.MinConsecutiveSum(nums, size)}");
        
        Console.WriteLine("\nO(n)");
    }
}