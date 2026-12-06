namespace Min_Max_Sum;

public class Solution
{
    public int? MaxConsecutiveSum(int[] nums, int size)
    {
        if (size > nums.Length)
            return null;
        
        int maxValue = GetFirstValue(nums, size);
        
        int tempValue = maxValue;
        for (int i = size; i < nums.Length; i++)
        {
            tempValue -= nums[i - size];
            tempValue += nums[i];
            
            if (tempValue > maxValue)
                maxValue = tempValue;
        }

        return maxValue;
    }

    public int? MinConsecutiveSum(int[] nums, int size)
    {
        if (size > nums.Length)
            return null;
        
        int minSum = GetFirstValue(nums, size);
        
        int tempValue = minSum;
        for (int i = size; i < nums.Length; i++)
        {
            tempValue -= nums[i - size];
            tempValue += nums[i];
            
            if (tempValue < minSum)
                minSum = tempValue;
        }
        
        return minSum;
    }
    
    // === Method === //
    int GetFirstValue(int[] nums, int size)
    {
        int value = 0;
        for (int i = 0; i < size; i++)
            value += nums[i];
        
        return value;
    }
}