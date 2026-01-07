using System;
using Bussines;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace UnitTest
{
    [TestClass]
    public class CalcTest
    {

        private CalcBussines calcBussines = null;

        [TestInitialize]
        public void InitializeTest()
        {
            this.calcBussines = new CalcBussines();
        }

        [TestMethod]
        public void AddSuccess()
        {
            int addExpected = 5;
            int addActual;

            addActual = this.calcBussines.Add(3, 2);

            Assert.AreEqual(addExpected, addActual);
        }

        [TestMethod]
        public void SubstractMajorZeroSuccess()
        {
            int substractExpected = 5;
            int substractActual;

            substractActual = this.calcBussines.Substract(10, 5);

            Assert.AreEqual(substractExpected, substractActual);
        }

        [TestMethod]
        public void SubstractEqualZeroSuccess()
        {
            int substractExpected = 0;
            int substractActual;

            substractActual = this.calcBussines.Substract(5, 5);

            Assert.AreEqual(substractExpected, substractActual);
        }

        [TestMethod]
        [ExpectedException(typeof(InvalidOperationException))]
        public void SubstractException()
        {
            int substractActual;

            substractActual = this.calcBussines.Substract(5, 10);

            Assert.Fail();
        }

        [TestMethod]
        public void MultiplySuccess()
        {
            int multiplyExpected = 10;
            int multiplyActual;

            multiplyActual = this.calcBussines.Multiply(5, 2);

            Assert.AreEqual(multiplyExpected, multiplyActual);
        }

        [TestMethod]
        public void DivideSuccess()
        {
            int divideExpected = 5;
            int divideActual;

            divideActual = this.calcBussines.Divide(10, 2);

            Assert.AreEqual(divideExpected, divideActual);
        }

        [TestMethod]
        [ExpectedException(typeof(DivideByZeroException))]
        public void DivideException()
        {
            int divideActual;

            divideActual = this.calcBussines.Divide(10, 0);

            Assert.Fail();
        }
    }
}
