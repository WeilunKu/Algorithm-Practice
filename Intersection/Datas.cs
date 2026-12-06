using System;

namespace Intersection;

public static class Datas
{
    public static int[] Sampling(int range=10)
    {
        int[] result = new int[range];

        for (int i = 0; i < range; i++)
            result[i] = Random.Shared.Next(range);
        
        return result;
    }
}