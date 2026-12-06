using System;
using System.Collections.Generic;

namespace AveragePair;

public class Solution
{
    public List<int[]> AveragePair(int[] nums, float avg)
    {
        int left, right;
        left = 0;
        right = nums.Length-1;
        
        List<int[]> result = new List<int[]>();

        while (right > left)
        {
            float tempAvg = (nums[left] + nums[right]) / 2f;

            if (tempAvg == avg)
            {
                int[] tmp = new int[2]{nums[left], nums[right]};
                
                result.Add(tmp);
                left++;
                right--;
            }
            
            if (tempAvg > avg)
                right--;
            
            else if (tempAvg < avg)
                left++;
        }
        
        return result;
    }

    public void Show(List<int[]> elems)
    {
        foreach (int[] item in elems)
            Console.WriteLine($"({item[0]}, {item[1]})");
    }
}