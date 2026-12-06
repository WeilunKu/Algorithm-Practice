using System;
using System.Collections.Generic;
using System.Linq;

namespace SameFrequency;

public class Solution
{
    Dictionary<char, int>[]? counters;
    char[][]? containers;

    
    // === API === //
    public bool SameFrequency(string A, string B)
    {
        Initialize();
        
        if (A.Equals(B)) return true;
        if (A.Length != B.Length) return false;
        
        containers![0] = A.ToArray();
        containers![1] = B.ToArray();
        
        UpdateCounter(containers[0], counters[0]);
        UpdateCounter(containers[1], counters[1]);

        foreach ((char key, int val) in counters[0])
        {
            if (!counters[1].ContainsKey(key) ||
                counters[1][key] != val)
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