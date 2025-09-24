using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using MasterPolPartners;
using System.Data.SqlClient;

namespace UnitTestProject1
{
    [TestClass]
    public class IntegrationTests
    {
        private const string ConnectionString = @"Data Source=ADCLG1;Initial Catalog=Korgozha_MasterPol_1095;Integrated Security=True;Encrypt=False";

        // === Тесты для MaterialCalculator ===

        /// <summary>
        /// Позитивный тест: проверяет корректность расчёта количества материала 
        /// для валидных входных данных (productTypeID=1, materialTypeID=1, 100 ед. продукции, 1.5×0.2).
        /// Согласно ТЗ, результат должен быть 38 (с учётом коэффициента производства и процента брака из БД).
        /// </summary>
        [TestMethod]
        public void TC_Material_01_Positive_ValidInput_Returns38()
        {
            var calc = new MasterPolPartners.MaterialCalculator(ConnectionString);
            int result = calc.CalculateRequiredMaterial(
                productTypeID: 1,
                materialTypeID: 1,
                productCount: 100,
                param1: 1.5,
                param2: 0.2
            );
            Assert.AreEqual(38, result);
        }

        /// <summary>
        /// Негативный тест: проверяет обработку недопустимого значения productCount = 0.
        /// Метод должен вернуть -1, так как количество продукции не может быть нулевым или отрицательным.
        /// </summary>
        [TestMethod]
        public void TC_Material_02_Negative_ZeroProductCount_ReturnsMinus1()
        {
            var calc = new MasterPolPartners.MaterialCalculator(ConnectionString);
            int result = calc.CalculateRequiredMaterial(
                productTypeID: 1,
                materialTypeID: 1,
                productCount: 0, // недопустимо
                param1: 1.5,
                param2: 0.2
            );
            Assert.AreEqual(-1, result);
        }

        // === Тесты для функциональности кнопок (через вынесенные методы) ===

        /// <summary>
        /// Позитивный тест для кнопки "Список партнёров со скидками" (button2).
        /// Проверяет, что метод GetPartnerDiscountCards() возвращает непустой список карточек,
        /// если в БД есть данные о партнёрах, их типах и истории продаж.
        /// </summary>
        [TestMethod]
        public void TC_Button2_01_Positive_GetPartnerCards_ReturnsNonEmptyList()
        {
            var form = new MasterPolPartners.FormTest("Admin");
            var cards = form.GetPartnerDiscountCards();
            Assert.IsTrue(cards.Count > 0, "Список партнёров не должен быть пустым.");
        }

        /// <summary>
        /// Позитивный тест для кнопки "История продаж партнёра" (button1).
        /// Проверяет, что при передаче существующего PartnerID (например, 1) 
        /// метод возвращает непустую строку с данными о продажах, включая упоминание "Продукт:".
        /// </summary>
        [TestMethod]
        public void TC_Button1_01_Positive_GetSalesHistory_ExistingPartner_ReturnsData()
        {
            // Предположим, что PartnerID = 1 существует и имеет продажи
            var form = new MasterPolPartners.FormTest("Admin");
            string history = form.GetPartnerSalesHistory(1);
            Assert.IsFalse(string.IsNullOrEmpty(history));
            Assert.IsTrue(history.Contains("Продукт:"), "История должна содержать данные о продажах.");
        }

        /// <summary>
        /// Негативный тест: проверяет поведение MaterialCalculator при недоступной БД.
        /// Поскольку все исключения внутри CalculateRequiredMaterial перехватываются,
        /// метод должен возвращать -1, а не выбрасывать SqlException.
        /// </summary>
        [TestMethod]
        public void TC_Button2_02_Negative_InvalidDataSource_ReturnsMinus1()
        {
            string badConn = @"Data Source=NONEXISTENT_SERVER;Initial Catalog=Korgozha_MasterPol_1095;Integrated Security=True;";
            var calc = new MasterPolPartners.MaterialCalculator(badConn);

            int result = calc.CalculateRequiredMaterial(1, 1, 100, 1.5, 0.2);

            Assert.AreEqual(-1, result, "При недоступной БД метод должен возвращать -1.");
        }

        /// <summary>
        /// Негативный тест для кнопки "История продаж партнёра" (button1).
        /// Проверяет поведение при запросе несуществующего PartnerID (999999).
        /// Ожидается: общее количество продаж = 0, скидка = 0%, и отсутствие записей о продуктах.
        /// </summary>
        [TestMethod]
        public void TC_Button1_02_Negative_NonExistentPartner_ReturnsZeroSales()
        {
            var form = new MasterPolPartners.FormTest("Admin");
            string history = form.GetPartnerSalesHistory(999999); // несуществующий ID
            Assert.IsTrue(history.Contains("Общее количество продаж: 0"));
            Assert.IsTrue(history.Contains("Индивидуальная скидка: 0%"));
            // Продуктов в списке быть не должно
            Assert.IsFalse(history.Contains("Продукт:"), "Для несуществующего партнёра не должно быть продаж.");
        }
    }
}