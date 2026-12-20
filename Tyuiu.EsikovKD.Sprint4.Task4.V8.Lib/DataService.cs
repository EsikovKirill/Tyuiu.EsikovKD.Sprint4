using tyuiu.cources.programming.interfaces.Sprint4;

namespace Tyuiu.EsikovKD.Sprint4.Task4.V8.Lib
{
    public class DataService : ISprint4Task4V8
    {
        public int[,] Calculate(int[,] matrix)
        {
            int[,] res = (int[,])matrix.Clone();
            for (int i = 0; i < res.GetLength(0); i++)
            {
                for (int j = 0; j < res.GetLength(1); j++)
                {
                    if (res[i, j] % 2 == 0)
                    {
                        res[i, j] = 1;
                    }
                }
            }
            return res;
        }
    }
}
