using System;

namespace SameFrequency;

internal class Program
{
    static void Main(string[] args)
    {
        Solution sol = new Solution();

        Console.Write("write: ");
        string[] inputs = Console.ReadLine()!.Split(' ');
        if (inputs.Length > 2) return;
        
        bool sameFreq = sol.SameFrequency(inputs[0], inputs[1]);
        string result = sameFreq
            ? "Same Frequency"
            : "Different Frequency";

        Console.WriteLine(
            $"datas \"{inputs[0]}\" & \"{inputs[1]}\" was {result}. \n\n" +
            $"O(n)");
    }
}


// abbc, aabc => false
// abba, abab => true