namespace Intersection;

internal class Program
{
    static void Main(string[] args)
    {
        Solution sol = new Solution();
        
        int[] A = Datas.Sampling();
        int[] B = Datas.Sampling();
        
        int[] resultIntersection = sol.Intersection(A, B);
        Console.WriteLine(
            $"A = {string.Join(",", A)}\n" +
            $"B = {string.Join(",", B)}\n" +
            $"Intersection: {string.Join(',', resultIntersection)}"
        );
    }
}