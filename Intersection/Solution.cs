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
            if (!counter.TryAdd(item, 0)) // 試著增加 counter 計分表, 沒有該 key 就回傳 false
                counter[item]++;
        }

        foreach (KeyValuePair<int, int> item in counter)
        {
            if (item.Value > 0)
                result?.Add(item.Key);
        }
        
        return result?.ToArray()!;
    }

    public void dictTest()
    {
        Dictionary<string, string> test = new Dictionary<string, string>();
        
        test.Add("k-1", "v-1");
        test.Add("k-2", "v-2");
        test.Add("k-3", "v-3");

        foreach (string key in test.Keys)
        {
            Console.WriteLine(test[key]);
        }
    }
}