namespace Algorithm_Practice;

class Program
{
    static void Main(string[] args)
    {
        Solution sol = new Solution();
        
        sol.SameFrequency("abbc", "aabc");
    }
}


// abbc, aabc => false
// abba, abab => true