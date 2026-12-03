namespace Intersection;

public class Solution
{
    public void Intersection(int[] A, int[] B)
    {
        int[] result;
        int[] C = [.. A, .. B];
        Dictionary<int, int> counter = new Dictionary<int, int>();

        for (int i = 0; i < C.Length; i++)
        {
            if (counter[i] != C[i])
                counter[C[i]] = 1;
            
            else counter[C[i]]++;
        }
    }
}