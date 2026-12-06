using System;

namespace MinSubarrayLength;
public class Solution
{
    public int MinSubarrayLength(int[] nums, int sum)
    {
        foreach (int n in nums)
        {
            if (n >= sum)
                return n;
        }
        
        return -1;
    }
}