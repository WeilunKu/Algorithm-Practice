namespace Algorithm_Practice;

public class Solution
{
    public int step = 0;
    
    public int BinarySearch(int[] nums, int target)
    {
        int min, max;

        min = 0;
        max = nums.Length - 1;

        while (min <= max)
        {
            step++;
            int middle = (min + max) / 2;
            
            if (nums[middle] == target)
                return middle;
            
            if (target > nums[middle])
                min = middle + 1;
            
            else if (target < nums[middle])
                max = middle - 1;
        }
        
        return -1;
    }
}