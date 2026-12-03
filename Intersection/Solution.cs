namespace Intersection;

public class Solution
{
    public void Intersection(int[] A, int[] B)
    {
        int[] result;

        HashSet<int> setA, setB, setC;
        setA = new HashSet<int>(A);
        setB = new HashSet<int>(B);
        setC = new HashSet<int>([.. A, .. B]);

        foreach (int item in setC)
        {
            Console.WriteLine(item);
        }
    }
}