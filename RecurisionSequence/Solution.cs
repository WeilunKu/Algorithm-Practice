namespace RecursionSequence;

public class Solution
{
    public int RS(int n)
    {
        // Base Case
        if (n == 1)
            return 10;
        
        // Recursive Case
        return RS(n - 1) + 15;
    }
}