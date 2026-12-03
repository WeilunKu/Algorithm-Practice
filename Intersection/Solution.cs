namespace Intersection;

public class Solution
{
    public void Intersection(int[] A, int[] B)
    {
        int[] result;

        HashSet<int> setA, setB, setC;
        setA = A.ToHashSet();
        setB = B.ToHashSet();
        setC = setA.Union(setB).ToHashSet();

        
    }
}