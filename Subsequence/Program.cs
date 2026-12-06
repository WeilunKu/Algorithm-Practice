using System;

namespace Subsequence;

internal class Program
{
    static void Main(string[] args)
    {
        Solution sol = new Solution();

        Console.WriteLine("Subsequence Problem");
        string target, text;
        Console.Write("Target: "); target = Console.ReadLine() ?? string.Empty;
        Console.Write("Text: "); text = Console.ReadLine() ?? string.Empty;
        
        bool isSequence = sol.IsSubsequence(target, text);
        
        Console.WriteLine(
            isSequence
            ? $"\"{target}\" is \"{text}\" subsequence \n"
            : $"\"{target}\" is not \"{text}\" subsequence \n"
        );
        
        Console.WriteLine("O(n)");
    }
}
