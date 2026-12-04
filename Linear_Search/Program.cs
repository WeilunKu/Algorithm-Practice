namespace Algorithm_Practice;

internal static class Program
{
    public static void Main(string[] args)
    {
        Solution sol = new Solution();

        int[] nums = Datas.numbers;
        int target = Random.Shared.Next(0, nums.Length);
        int resultIndex = sol.LinearSearch(nums, target);

        Console.WriteLine(
            resultIndex != -1
                ? $"Found number {target} at index {resultIndex}."
                : $"Target {target} does not exist"
        );
        
        Console.WriteLine($"Found it after {sol.step} steps.\n");

        Console.WriteLine(
            "Worst Case Performance: O(n) \n" +
            "Best Case Performance: O(1) \n" +
            "Average Case Performance: O(n/1)"
        );
    }
}