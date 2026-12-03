namespace Intersection;

public class Solution
{
    public void Intersection(int[] A, int[] B)
    {
        int[] result, C;

        HashSet<int> setA, setB;
        setA = A.ToHashSet();
        setB = B.ToHashSet();
        
        C = setA.Concat(setB).ToArray();
        
        foreach (int item in C)
            Console.WriteLine(item);
        
    }
}