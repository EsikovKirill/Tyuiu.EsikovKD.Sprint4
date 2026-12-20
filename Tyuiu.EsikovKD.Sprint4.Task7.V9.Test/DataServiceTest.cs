using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;

using Tyuiu.EsikovKD.Sprint4.Task7.V9.Lib;

namespace Tyuiu.EsikovKD.Sprint4.Task7.V9.Test
{
    [TestClass]
    public class DataServiceTest
    {
        [TestMethod]
        public void CheckCalculateValid()
        {
            DataService ds = new DataService();
            int res = ds.Calculate(3, 3, "864299753");
            Assert.AreEqual(4, res);
        }
    }
}
