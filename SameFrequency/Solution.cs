namespace Algorithm_Practice;

public class Solution
{
    Dictionary<char, int> counterA;
    Dictionary<char, int> counterB;

    public Solution()
    {
        counterA = new Dictionary<char, int>();
        counterB = new Dictionary<char, int>();
    }
    
    
    // === API === //
    public void SameFrequency(string A, string B)
    {
        char[] arrA = A.ToArray();
        char[] arrB = B.ToArray();

        if (arrA.Length != arrB.Length) return;
        
        UpdateCounter(arrA, counterA);
        UpdateCounter(arrB, counterB);
        
        Show(counterA);
        Show(counterB);
    }
    
    
    // === Method === //
    void UpdateCounter(
        char[] container,
        Dictionary<char, int> counter)
    {
        foreach (char item in container)
        {
            if (!counter.TryAdd(item, 1))
                counter[item]++;
        }
    }

    void Show(char[] arr)
    {
        Console.WriteLine(string.Join(',', arr));
    }

    void Show(Dictionary<char, int> counter)
    {
        Console.WriteLine(string.Join(',', counter));
    }
}