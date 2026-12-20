using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;

using Tyuiu.EsikovKD.Sprint4.Task3.V26.Lib;

namespace Tyuiu.EsikovKD.Sprint4.Task3.V26.Test
{
    [TestClass]
    public class DataServiceTest
    {
        [TestMethod]
        public void CheckCalculateValid()
        {
            DataService ds = new DataService();
            int[,] array = {
                { 4, 3, 2, 6, 2 },
                { 5, 2, 2, 5, 6 },
                { 2, 5, 4, 5, 6 },
                { 4, 5, 2, 4, 6 },
                { 6, 5, 4, 3, 6 }
            };
            int res = ds.Calculate(array);
            Assert.AreEqual(6, res);
        }
    }
}
