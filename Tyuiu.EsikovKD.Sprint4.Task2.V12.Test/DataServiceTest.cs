using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;

using Tyuiu.EsikovKD.Sprint4.Task2.V12.Lib;

namespace Tyuiu.EsikovKD.Sprint4.Task2.V12.Test
{
    [TestClass]
    public class DataServiceTest
    {
        [TestMethod]
        public void CheckCalculateValid()
        {
            DataService ds = new DataService();
            int[] array = { 4, 5, 6, 7, 8, 9, 4, 5, 6, 7, 8, 9, 4, 5 };
            int res = ds.Calculate(array);
            Assert.AreEqual(47, res);
        }
    }
}
