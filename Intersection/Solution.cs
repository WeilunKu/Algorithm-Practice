namespace Intersection;

public class Solution
{
    public int[] Intersection(int[] A, int[] B)
    {
        // init
        int[] C;
        List<int> result = new List<int>();
        HashSet<int> setA, setB;
        Dictionary<int, int> counter = new Dictionary<int, int>();

        // logics
        setA = A.ToHashSet();
        setB = B.ToHashSet();
        
        C = setA.Concat(setB).ToArray();

        foreach (int item in C)
        {
            if (!counter.TryAdd(item, 0)) // 試著增加 counter 計分表, 檢查沒有 key 就回傳 false
                counter[item]++;
        }

        foreach (KeyValuePair<int, int> item in counter)
        {
            if (item.Value > 0)
                result?.Add(item.Key);
        }
        
        return result?.ToArray()!;
    }
}