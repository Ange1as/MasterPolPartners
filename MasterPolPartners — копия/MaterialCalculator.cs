using System;
using System.Data.SqlClient;

namespace MasterPolPartners
{
    public class MaterialCalculator
    {
        private readonly string _connectionString;

        public MaterialCalculator(string connectionString)
        {
            _connectionString = connectionString;
        }

        /// <summary>
        /// Получает коэффициент производства для типа продукции.
        /// </summary>
        protected virtual double GetProductionCoefficient(int productTypeID)
        {
            using (SqlConnection connection = new SqlConnection(_connectionString))
            {
                connection.Open();
                string query = "SELECT ProductionCoefficient FROM ProductTypes WHERE ProductTypeID = @ProductTypeID";
                using (SqlCommand cmd = new SqlCommand(query, connection))
                {
                    cmd.Parameters.AddWithValue("@ProductTypeID", productTypeID);
                    var result = cmd.ExecuteScalar();
                    if (result == null || result == DBNull.Value)
                        throw new ArgumentException("Тип продукции не найден.");
                    return Convert.ToDouble(result);
                }
            }
        }

        /// <summary>
        /// Получает процент брака (отходов) для типа материала.
        /// </summary>
        protected virtual double GetWastePercentage(int materialTypeID)
        {
            using (SqlConnection connection = new SqlConnection(_connectionString))
            {
                connection.Open();
                string query = "SELECT WastePercentage FROM MaterialTypes WHERE MaterialTypeID = @MaterialTypeID";
                using (SqlCommand cmd = new SqlCommand(query, connection))
                {
                    cmd.Parameters.AddWithValue("@MaterialTypeID", materialTypeID);
                    var result = cmd.ExecuteScalar();
                    if (result == null || result == DBNull.Value)
                        throw new ArgumentException("Тип материала не найден.");
                    return Convert.ToDouble(result);
                }
            }
        }

        /// <summary>
        /// Рассчитывает необходимое количество материала с учётом брака.
        /// </summary>
        /// <param name="productTypeID">ID типа продукции</param>
        /// <param name="materialTypeID">ID типа материала</param>
        /// <param name="productCount">Количество продукции</param>
        /// <param name="param1">Параметр 1 (например, длина)</param>
        /// <param name="param2">Параметр 2 (например, ширина)</param>
        /// <returns>Необходимое количество материала (округлённое вверх), или -1 при ошибке</returns>
        public int CalculateRequiredMaterial(int productTypeID, int materialTypeID, int productCount, double param1, double param2)
        {
            // Валидация входных параметров
            if (productCount <= 0 || param1 <= 0 || param2 <= 0)
                return -1;

            try
            {
                double productionCoefficient = GetProductionCoefficient(productTypeID);
                double wastePercentage = GetWastePercentage(materialTypeID);

                double materialPerUnit = param1 * param2 * productionCoefficient;
                double totalMaterial = materialPerUnit * productCount;
                double totalWithWaste = totalMaterial * (1 + wastePercentage / 100.0);

                return (int)Math.Ceiling(totalWithWaste);
            }
            catch
            {
                // Любая ошибка (БД, преобразование и т.д.) → возвращаем -1
                return -1;
            }
        }
    }
}