namespace Algorithm_Practice;

public class Solution
{
    public int step = 0;
    public int LinearSearch(int[] nums, int target)
    {
        for (int i = 0; i < nums.Length; i++)
        {
            step++;
            if (nums[i] == target)
                return i;
        }
        
        return -1;
    }
}