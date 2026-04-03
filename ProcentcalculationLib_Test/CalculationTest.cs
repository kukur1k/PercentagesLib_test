using ProcentCalculation;

namespace ProcentcalculationLib_Test
{
    [TestClass]
    public class CalculationTest
    {
        

        [TestMethod]
        public void GetProcentByNumber_ReturnsResult()
        {
            var result = ProcentCalculation.ProcentCalculation.GetProcentByNumber(100, 50);
            Assert.AreEqual(50, result);
        }

        [TestMethod]
        public void GetProcentByNumber_InsertNaN_ReturnsException()
        {
            //ввочим не число для проверки обработки ошибок
            var result = ProcentCalculation.ProcentCalculation.GetProcentByNumber(double.NaN, 50);
            Assert.IsTrue(double.IsNaN(result));
        }

        [TestMethod]
        public void GetNumberByProcent_ReturnsResult()
        {
            var result = ProcentCalculation.ProcentCalculation.GetNumberByProcent(50, 100);
            Assert.AreEqual(200, result);
        }

        [TestMethod]
        public void GetNumberByProcent_ReturnsDivByZero()
        {
            //делим на 0 для проверки обработки ошибок
            var result = ProcentCalculation.ProcentCalculation.GetNumberByProcent(0, 100);
            Assert.AreEqual(-1, result);
        }

        [TestMethod]
        public void GetProcentOccourencebyNumbers_ReturnsResult()
        {
            var result = ProcentCalculation.ProcentCalculation.GetProcentOccourencebyNumbers(50, 100);
            Assert.AreEqual(50, result);
        }

        [TestMethod]
        public void GetProcentOccourencebyNumbers_ReturnsDivByZero()
        {
            //делим на 0 для проверки обработки ошибок
            var result = ProcentCalculation.ProcentCalculation.GetProcentOccourencebyNumbers(50, 0);
            Assert.AreEqual(-1, result);
        }


    }
}

