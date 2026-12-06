using System;

namespace Palindrome;

class Program
{
    static void Main(string[] args)
    {
        Solution sol = new Solution();

        string[] texts = Datas.Texts;
        int textLength = texts.Length;
        int randomIndex = Random.Shared.Next(textLength);
        string text = texts[randomIndex];
        
        bool isPalindrome = sol.IsPalindrome(text);

        Console.WriteLine(
            isPalindrome
                ? $"{text} is Palindrome"
                : $"{text} is not Palindrome"
        );
        
        Console.WriteLine("O(n)");
    }
}