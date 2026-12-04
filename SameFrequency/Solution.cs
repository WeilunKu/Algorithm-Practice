namespace Algorithm_Practice;

public class Solution
{
    Dictionary<char, int>[] counters;
    char[][] containers;

    public Solution()
    {
        Initialize();
    }
    
    // === API === //
    public bool SameFrequency(string A, string B)
    {
        containers[0] = A.ToArray();
        containers[1] = B.ToArray();

        if (containers[0].Length != containers[1].Length)
            return false;
        
        UpdateCounter(containers[0], counters[0]);
        UpdateCounter(containers[1], counters[1]);
        
        Show(counters[0]);
        Show(counters[1]);

        foreach (KeyValuePair<char, int> item in counters[0])
        {
            if (counters[1][item.Key] != item.Value ||
                counters[0][item.Key] != counters[1][item.Key])
                return false;
        }
        
        return true;
    }
    
    
    // === Method === //
    void Initialize()
    {
        counters = new Dictionary<char, int>[2];
        containers = new char[2][];
        
        counters[0] = new Dictionary<char, int>();
        counters[1] = new Dictionary<char, int>();

        containers[0] = new char[] { };
        containers[1] = new char[] { };
    }
    
    void UpdateCounter(char[] container, Dictionary<char, int> counter)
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