namespace Algorithm_Practice;

internal static class Program
{
    public static void Main(string[] args)
    {
        Solution sol = new Solution();

        int[] nums = Datas.numbers;
        int target = 24;
        int indexResult = sol.LinearSearch(nums, target);

        Console.WriteLine(
            indexResult != -1
                ? $"Found number {target} at index {indexResult}.\n"
                : "Target does not exist\n"
        );

        Console.WriteLine(
        "Worst Case Performance: O(n)\n" +
        "Best Case Performance: O(1)\n" +
        "Average Case Performance: O(n/1)"
        );
    }
}