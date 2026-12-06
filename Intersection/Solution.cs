using System.Collections.Generic;
using System.Linq;

namespace Intersection;

public class Solution
{
    Dictionary<int, int> counter;

    public Solution()
    {
        counter = new Dictionary<int, int>();
    }
    
    // === API === //
    public int[] Intersection(int[] A, int[] B)
    {
        // init
        int[] C;
        List<int> result = new List<int>();
        HashSet<int> setA, setB;

        // logics
        setA = A.ToHashSet();
        setB = B.ToHashSet();
        
        C = setA.Concat(setB).ToArray();

        AppendCounter(C);
        UpdateResult(ref result);
        
        return result.ToArray();
    }
    
    // === Methods === //
    void AppendCounter(int[] container)
    {
        foreach (int item in container)
        {
            // 試著增加 counter 計分表, 檢查沒有 key 就回傳 false
            if (!counter.TryAdd(item, 0)) 
                counter[item]++;
        }
    }

    void UpdateResult(ref List<int> result)
    {
        foreach (KeyValuePair<int, int> item in counter)
        {
            if (item.Value > 0)
                result?.Add(item.Key);
        }
    }
}