namespace Subsequence;

public class Solution
{


    public bool IsSubsequence(string target, string text)
    {
        if (text.Length == 0) return true;
        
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