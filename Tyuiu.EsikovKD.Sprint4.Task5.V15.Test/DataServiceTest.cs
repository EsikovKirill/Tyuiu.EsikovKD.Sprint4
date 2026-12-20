using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;

using Tyuiu.EsikovKD.Sprint4.Task5.V15.Lib;

namespace Tyuiu.EsikovKD.Sprint4.Task5.V15.Test
{
    [TestClass]
    public class DataServiceTest
    {
        [TestMethod]
        public void CheckCalculateValid()
        {
            DataService ds = new DataService();
            int[,] matrix =
            {
                { -6, 3, 0, 4, -1 },
                { 2, -3, 1, -2, 4 },
                { 0, 0, 4, -5, 3 },
                { 1, -1, 2, -4, 0 },
                { -2, 4, -6, 1, 1 }
            };
            int res = ds.Calculate(matrix);
            Assert.AreEqual(30, res);
        }
    }
}
