namespace Algorithm_Practice;

class Program
{
    static void Main(string[] args)
    {
        Solution sol = new Solution();

        Console.WriteLine(sol.SameFrequency("abbaac", "aabadc"));
    }
}


// abbc, aabc => false
// abba, abab => true