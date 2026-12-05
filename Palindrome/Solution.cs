namespace Palindrome;

public class Solution
{
    public bool IsPalindrome(string text)
    {
        int min, max;
        min = 0;
        max = text.Length - 1;
        
        while (max >= min)
        {
            if (!text[min].Equals(text[max])) return false;
            
            min++;
            max--;
        }
        
        return true;
    }
}