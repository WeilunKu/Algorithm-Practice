using System;

namespace MinSubLength;
public class Solution
{
    public int MinSubLength(int[] nums, int sum)
    {
        float minLength = float.PositiveInfinity;
        int left, right, currentSum;
        left = right = currentSum = 0;

        while (right < nums.Length)
        {
            currentSum += nums[right];

            while (currentSum >= sum)
            {
                // update the value of minLength
                int tempLength = right - left + 1;
                if (minLength > tempLength)
                    minLength = tempLength;
                
                currentSum -= nums[left];
                left++;
            }
            
            right++;
        }
        
        if (float.IsPositiveInfinity(minLength))
            return 0;
        
        return (int)minLength;
    }
}

// [9, 8, 1, 4, 9, 5, 1, 2], 11