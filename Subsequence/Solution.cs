using System;

namespace Subsequence;

public class Solution
{
    public bool IsSubsequence(string target, string text)
    {
        Console.WriteLine($"target is empty string: {target.Equals(string.Empty)}");
        if (target.Equals(string.Empty))
            return true;
        
        int pointerTarget = 0;

        foreach (char t in text)
        {
            if (target[pointerTarget] == t)
            {
                pointerTarget++;
                
                if (pointerTarget >= target.Length)
                    return true;
            }
        }
        
        return false;
    }
}

// book, brooklyn