namespace Intersection;

internal class Program
{
    static void Main(string[] args)
    {
        Solution sol = new Solution();
        
        int[] A = new int[] { 1, 1, 2, 2, 3 };
        int[] B = new int[] { 1, 5, 3, 7, 4 };
        
        int[] resultIntersection = sol.Intersection(A, B);
        Console.WriteLine($"Intersection: {string.Join(',', resultIntersection)}");
    }
}