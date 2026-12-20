using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;

using Tyuiu.EsikovKD.Sprint4.Task0.V28.Lib;

namespace Tyuiu.EsikovKD.Sprint4.Task0.V28.Test
{
    [TestClass]
    public class DataServiceTest
    {
        [TestMethod]
        public void CheckGetMultEvenArrElValid()
        {
            DataService ds = new DataService();
            int[] array = { 9, 8, 4, 6, 9, 4, 3, 6, 1, 2 };
            int res = ds.GetMultEvenArrEl(array);
            Assert.AreEqual(9216, res);
        }
    }
}
