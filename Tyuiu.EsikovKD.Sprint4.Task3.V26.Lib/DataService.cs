using tyuiu.cources.programming.interfaces.Sprint4;

namespace Tyuiu.EsikovKD.Sprint4.Task3.V26.Lib
{
    public class DataService : ISprint4Task3V26
    {
        public int Calculate(int[,] array)
        {
            int res = array[1, 0];
            for (int j = 1; j < array.GetLength(1); j++)
            {
                if (array[1, j] > res)
                {
                    res = array[1, j];
                }
            }
            return res;
        }
    }
}
