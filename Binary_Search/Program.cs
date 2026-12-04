namespace Algorithm_Practice;

internal class Program
{
    static void Main(string[] args)
    {
        Solution sol = new Solution();
        
        int[] nums = Datas.numbers; // Sorted Array
        int target = Random.Shared.Next(0, nums.Length);
        int resultIndex = sol.BinarySearch(nums, target);
        
        
        Console.WriteLine(
            resultIndex == -1
                ? $"Target {target} Not Found."
                : $"Found Number {nums[target]} At Index {resultIndex}."
        );
        Console.WriteLine($"After {sol.step} Steps. \n");
        
        Console.WriteLine(
            "Worst Case Performance: O(log n) \n" +
            "Best Case Performance: O(1) \n" +
            "Average Case Performance: O(log n)"
        );
    }
}