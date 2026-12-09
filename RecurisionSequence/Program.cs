namespace RecursionSequence;

class Program
{
    static void Main(string[] args)
    {
        Solution sol = new Solution();

        int n = 5;
        for (int i = 1; i <= n; i++)
        {
            Console.WriteLine($"RS({i}) = {sol.RS(i)}");
        }
    }
}