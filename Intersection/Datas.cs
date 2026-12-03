namespace Intersection;

public class Datas
{
    public static int[] Sampling(int rate=10)
    {
        int[] result = new int[rate];

        for (int i = 0; i < rate; i++)
            result[i] = Random.Shared.Next(rate);
        
        return result;
    }
}