using System.Collections.Generic;

namespace AveragePair;

    internal class Program
    {
        static void Main(string[] args)
        {
            Solution sol = new Solution();
            
            int[] nums = {-11, 0, 1, 2, 3, 9, 14, 17, 21};
            float avg = 1.5f;
            
            List<int[]> resultPair = sol.AveragePair(nums, avg);
            sol.Show(resultPair);
        }
    }

// Sorted Array: [-11, 0, 1, 2, 3, 9, 14, 17, 21]
// Find any pair that has average of the given number
// => [(-11, 14), (0, 3), (1, 2)]: 1.5