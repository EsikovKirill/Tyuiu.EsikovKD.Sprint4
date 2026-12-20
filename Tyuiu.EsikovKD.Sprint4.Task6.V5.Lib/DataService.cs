using tyuiu.cources.programming.interfaces.Sprint4;

namespace Tyuiu.EsikovKD.Sprint4.Task6.V5.Lib
{
    public class DataService : ISprint4Task6V5
    {
        public int Calculate(string[] array)
        {
            string[] found = Array.FindAll(array, s => s.Length == 5);
            int res = found.Length;
            return res;
        }
    }
}
