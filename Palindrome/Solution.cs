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
            Console.WriteLine($"min: {min}, max: {max}");

            min++;
            max--;
        }
        
        return true;
    }
}