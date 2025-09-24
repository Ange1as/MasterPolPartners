using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace MasterPolPartners
{
    public partial class FormTest : Form
    {
        private string _role; // Роль пользователя
        private List<TabPage> _allTabs;

        public FormTest(string role)
        {
            InitializeComponent();
            _role = role;
            this.Text = "Подсистема для работы с партнерами компании «Мастер пол»";

            // Скрыть вкладки в зависимости от роли
            HideTabsBasedOnRole();

            // Загрузить данные по умолчанию (например, материалы)
            LoadMaterialsData();
        }

        private void HideTabsBasedOnRole()
        {
            if (tabControl1 == null) return;

            // При первом вызове — сохраняем все вкладки
            if (_allTabs == null)
            {
                _allTabs = new List<TabPage>();
                foreach (TabPage page in tabControl1.TabPages)
                {
                    _allTabs.Add(page);
                }
            }

            // Очищаем TabControl
            tabControl1.TabPages.Clear();

            // Добавляем только нужные вкладки
            switch (_role)
            {
                case "Admin":
                    foreach (TabPage page in _allTabs)
                    {
                        tabControl1.TabPages.Add(page);
                    }
                    break;

                case "Manager":
                    AddTabIfExist("Партнеры");
                    AddTabIfExist("Типы партнеров");
                    AddTabIfExist("Требования к материалу продукта");
                    AddTabIfExist("Продукты");
                    AddTabIfExist("Типы продуктов");
                    AddTabIfExist("История продаж");
                    break;

                case "Supplier":
                    AddTabIfExist("Материалы");
                    AddTabIfExist("Типы материалов");
                    AddTabIfExist("Поставки");
                    break;
                case "Partner":
                    AddTabIfExist("Типы продуктов");
                    AddTabIfExist("Продукты");
                    AddTabIfExist("История продаж");
                    break;
            }
        }

        private void AddTabIfExist(string tabText)
        {
            TabPage page = _allTabs.FirstOrDefault(tp => tp.Text == tabText);
            if (page != null && !tabControl1.TabPages.Contains(page))
            {
                tabControl1.TabPages.Add(page);
            }
        }
        private void LoadMaterialsData()
        {
            // Загрузка данных для первой вкладки (например, Материалы)
            if (tabControl1.SelectedTab == tabControl1.TabPages["Материалы"])
            {
                // Здесь можно загрузить данные из БД
                // Например: dataAdapter.Fill(dataTable);
            }
        }
        private void deliveriesBindingNavigatorSaveItem_Click(object sender, EventArgs e)
        {
            this.Validate();
            this.deliveriesBindingSource.EndEdit();
            this.tableAdapterManager.UpdateAll(this.korgozha_MasterPol_1095DataSet);

        }

        private void FormTest_Load(object sender, EventArgs e)
        {

            // TODO: данная строка кода позволяет загрузить данные в таблицу "korgozha_MasterPol_1095DataSet.Suppliers". При необходимости она может быть перемещена или удалена.
            this.deliveriesTableAdapter.Fill(this.korgozha_MasterPol_1095DataSet.Deliveries);
            // TODO: данная строка кода позволяет загрузить данные в таблицу "korgozha_MasterPol_1095DataSet.Suppliers". При необходимости она может быть перемещена или удалена.
            this.suppliersTableAdapter.Fill(this.korgozha_MasterPol_1095DataSet.Suppliers);
            // TODO: данная строка кода позволяет загрузить данные в таблицу "korgozha_MasterPol_1095DataSet.SalesHistory". При необходимости она может быть перемещена или удалена.
            this.salesHistoryTableAdapter.Fill(this.korgozha_MasterPol_1095DataSet.SalesHistory);
            // TODO: данная строка кода позволяет загрузить данные в таблицу "korgozha_MasterPol_1095DataSet.ProductTypes". При необходимости она может быть перемещена или удалена.
            this.productTypesTableAdapter.Fill(this.korgozha_MasterPol_1095DataSet.ProductTypes);
            // TODO: данная строка кода позволяет загрузить данные в таблицу "korgozha_MasterPol_1095DataSet.Products". При необходимости она может быть перемещена или удалена.
            this.productsTableAdapter.Fill(this.korgozha_MasterPol_1095DataSet.Products);
            // TODO: данная строка кода позволяет загрузить данные в таблицу "korgozha_MasterPol_1095DataSet.ProductMaterialRequirements". При необходимости она может быть перемещена или удалена.
            this.productMaterialRequirementsTableAdapter.Fill(this.korgozha_MasterPol_1095DataSet.ProductMaterialRequirements);
            // TODO: данная строка кода позволяет загрузить данные в таблицу "korgozha_MasterPol_1095DataSet.PartnerTypes". При необходимости она может быть перемещена или удалена.
            this.partnerTypesTableAdapter.Fill(this.korgozha_MasterPol_1095DataSet.PartnerTypes);
            // TODO: данная строка кода позволяет загрузить данные в таблицу "korgozha_MasterPol_1095DataSet.Partners". При необходимости она может быть перемещена или удалена.
            this.partnersTableAdapter.Fill(this.korgozha_MasterPol_1095DataSet.Partners);
            // TODO: данная строка кода позволяет загрузить данные в таблицу "korgozha_MasterPol_1095DataSet.MaterialTypes". При необходимости она может быть перемещена или удалена.
            this.materialTypesTableAdapter.Fill(this.korgozha_MasterPol_1095DataSet.MaterialTypes);
            // TODO: данная строка кода позволяет загрузить данные в таблицу "korgozha_MasterPol_1095DataSet.Materials". При необходимости она может быть перемещена или удалена.
            this.materialsTableAdapter.Fill(this.korgozha_MasterPol_1095DataSet.Materials);
            // TODO: данная строка кода позволяет загрузить данные в таблицу "korgozha_MasterPol_1095DataSet.Employees". При необходимости она может быть перемещена или удалена.
            this.employeesTableAdapter.Fill(this.korgozha_MasterPol_1095DataSet.Employees);

        }

        private void сохранитьToolStripButton_Click(object sender, EventArgs e)
        {
            this.Validate();
            this.deliveriesBindingSource.EndEdit();
            this.tableAdapterManager.UpdateAll(this.korgozha_MasterPol_1095DataSet);
        }

        private void сохранитьToolStripButton1_Click(object sender, EventArgs e)
        {
            this.Validate();
            this.deliveriesBindingSource.EndEdit();
            this.tableAdapterManager.UpdateAll(this.korgozha_MasterPol_1095DataSet);
        }

        private void сохранитьToolStripButton2_Click(object sender, EventArgs e)
        {
            this.Validate();
            this.deliveriesBindingSource.EndEdit();
            this.tableAdapterManager.UpdateAll(this.korgozha_MasterPol_1095DataSet);
        }

        private void сохранитьToolStripButton3_Click(object sender, EventArgs e)
        {
            this.Validate();
            this.deliveriesBindingSource.EndEdit();
            this.tableAdapterManager.UpdateAll(this.korgozha_MasterPol_1095DataSet);
        }

        private void сохранитьToolStripButton4_Click(object sender, EventArgs e)
        {
            this.Validate();
            this.deliveriesBindingSource.EndEdit();
            this.tableAdapterManager.UpdateAll(this.korgozha_MasterPol_1095DataSet);
        }

        private void сохранитьToolStripButton5_Click(object sender, EventArgs e)
        {
            this.Validate();
            this.deliveriesBindingSource.EndEdit();
            this.tableAdapterManager.UpdateAll(this.korgozha_MasterPol_1095DataSet);
        }

        private void сохранитьToolStripButton6_Click(object sender, EventArgs e)
        {
            this.Validate();
            this.deliveriesBindingSource.EndEdit();
            this.tableAdapterManager.UpdateAll(this.korgozha_MasterPol_1095DataSet);
        }

        private void сохранитьToolStripButton7_Click(object sender, EventArgs e)
        {
            this.Validate();
            this.deliveriesBindingSource.EndEdit();
            this.tableAdapterManager.UpdateAll(this.korgozha_MasterPol_1095DataSet);
        }
        private void сохранитьToolStripButton8_Click(object sender, EventArgs e)
        {
            this.Validate();
            this.deliveriesBindingSource.EndEdit();
            this.tableAdapterManager.UpdateAll(this.korgozha_MasterPol_1095DataSet);
        }

        private void сохранитьToolStripButton9_Click(object sender, EventArgs e)
        {
            this.Validate();
            this.deliveriesBindingSource.EndEdit();
            this.tableAdapterManager.UpdateAll(this.korgozha_MasterPol_1095DataSet);
        }
        private void сохранитьToolStripButton10_Click(object sender, EventArgs e)
        {
            this.Validate();
            this.deliveriesBindingSource.EndEdit();
            this.tableAdapterManager.UpdateAll(this.korgozha_MasterPol_1095DataSet);
        }

        private void tabControl1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void вырезатьToolStripButton_Click(object sender, EventArgs e)
        {

        }

        private void вставкаToolStripButton_Click(object sender, EventArgs e)
        {

        }

        private void создатьToolStripButton_Click(object sender, EventArgs e)
        {

        }

        private void открытьToolStripButton_Click(object sender, EventArgs e)
        {

        }

        private void печатьToolStripButton_Click(object sender, EventArgs e)
        {

        }

        private void копироватьToolStripButton_Click(object sender, EventArgs e)
        {

        }

        private void bindingNavigator4_RefreshItems(object sender, EventArgs e)
        {

        }

        private decimal GetTotalSalesQuantity(int partnerID)
        {
            string connectionString = @"Data Source=ADCLG1;Initial Catalog=Korgozha_MasterPol_1095;Integrated Security=True;Encrypt=False";

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                string query = @"
            SELECT ISNULL(SUM(s.Quantity), 0) AS TotalQuantity
            FROM SalesHistory s
            WHERE s.PartnerID = @PartnerID";

                using (SqlCommand cmd = new SqlCommand(query, connection))
                {
                    cmd.Parameters.AddWithValue("@PartnerID", partnerID);
                    connection.Open();
                    return Convert.ToDecimal(cmd.ExecuteScalar());
                }
            }
        }

        private decimal CalculateDiscount(decimal totalQuantity)
        {
            if (totalQuantity < 10000) return 0;
            else if (totalQuantity < 50000) return 5;
            else if (totalQuantity < 300000) return 10;
            else return 15;
        }

        // В FormTest.cs
        public List<string> GetPartnerDiscountCards()
        {
            string connectionString = @"Data Source=ADCLG1;Initial Catalog=Korgozha_MasterPol_1095;Integrated Security=True;Encrypt=False";
            List<string> partnerCards = new List<string>();

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                connection.Open();

                string queryPartners = @"
            SELECT p.PartnerID, p.CompanyName, pt.TypeName, p.DirectorName, p.Phone, p.Rating
            FROM Partners p
            JOIN PartnerTypes pt ON p.TypeID = pt.TypeID";

                using (SqlCommand cmd = new SqlCommand(queryPartners, connection))
                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        int partnerID = Convert.ToInt32(reader["PartnerID"]);
                        string companyName = reader["CompanyName"].ToString();
                        string typeName = reader["TypeName"].ToString();
                        string directorName = reader["DirectorName"].ToString();
                        string phone = reader["Phone"].ToString();
                        int rating = Convert.ToInt32(reader["Rating"]);

                        // Эти методы должны быть доступны в классе FormTest
                        decimal totalQuantity = GetTotalSalesQuantity(partnerID);
                        decimal discount = CalculateDiscount(totalQuantity);

                        string card = $@"
Тип | Наименование партнера                         {discount}%
{typeName} | {companyName}
Директор
{phone}
Рейтинг: {rating}";

                        partnerCards.Add(card.Trim());
                    }
                }
            }

            return partnerCards; // <-- ОБЯЗАТЕЛЬНО вернуть значение
        }

        public string GetPartnerSalesHistory(int partnerID)
        {
            string connectionString = @"Data Source=ADCLG1;Initial Catalog=Korgozha_MasterPol_1095;Integrated Security=True;Encrypt=False";

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                connection.Open();

                // Общее количество продаж
                string queryTotalSales = @"
            SELECT ISNULL(SUM(s.Quantity), 0) AS TotalQuantity
            FROM SalesHistory s
            WHERE s.PartnerID = @PartnerID";

                decimal totalQuantity;
                using (SqlCommand cmd = new SqlCommand(queryTotalSales, connection))
                {
                    cmd.Parameters.AddWithValue("@PartnerID", partnerID);
                    totalQuantity = Convert.ToDecimal(cmd.ExecuteScalar());
                }

                // Расчёт скидки
                decimal discount = 0;
                if (totalQuantity >= 300000)
                    discount = 15;
                else if (totalQuantity >= 50000)
                    discount = 10;
                else if (totalQuantity >= 10000)
                    discount = 5;
                // иначе 0

                // Формируем сообщение
                string message = $"Общее количество продаж: {totalQuantity}\n";
                message += $"Индивидуальная скидка: {discount}%\n\n";

                // Детали продаж
                string querySalesDetails = @"
            SELECT p.ProductName, s.Quantity, s.SaleDate
            FROM SalesHistory s
            JOIN Products p ON s.ProductID = p.ProductID
            WHERE s.PartnerID = @PartnerID
            ORDER BY s.SaleDate DESC";

                using (SqlCommand cmdDetails = new SqlCommand(querySalesDetails, connection))
                {
                    cmdDetails.Parameters.AddWithValue("@PartnerID", partnerID);
                    using (SqlDataReader reader = cmdDetails.ExecuteReader())
                    {
                        bool hasSales = false;
                        while (reader.Read())
                        {
                            hasSales = true;
                            message += $"Продукт: {reader["ProductName"]}, ";
                            message += $"Количество: {reader["Quantity"]}, ";
                            message += $"Дата: {reader["SaleDate"]}\n";
                        }

                        if (!hasSales)
                        {
                            message += "Продажи отсутствуют.\n";
                        }
                    }
                }

                return message; // <-- ОБЯЗАТЕЛЬНО вернуть значение
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            string connectionString = @"Data Source=ADCLG1;Initial Catalog=Korgozha_MasterPol_1095;Integrated Security=True;Encrypt=False";

            List<string> partnerCards = new List<string>();

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                connection.Open();

                string queryPartners = @"
            SELECT p.PartnerID, p.CompanyName, pt.TypeName, p.DirectorName, p.Phone, p.Rating
            FROM Partners p
            JOIN PartnerTypes pt ON p.TypeID = pt.TypeID";

                using (SqlCommand cmd = new SqlCommand(queryPartners, connection))
                {
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            int partnerID = Convert.ToInt32(reader["PartnerID"]);
                            string companyName = reader["CompanyName"].ToString();
                            string typeName = reader["TypeName"].ToString();
                            string directorName = reader["DirectorName"].ToString();
                            string phone = reader["Phone"].ToString();
                            int rating = Convert.ToInt32(reader["Rating"]);

                            // Вызов метода без передачи соединения
                            decimal totalQuantity = GetTotalSalesQuantity(partnerID);
                            decimal discount = CalculateDiscount(totalQuantity);

                            string card = $@"
                            Тип | Наименование партнера                         {discount}%
                            {typeName} | {companyName}
                            Директор
                            {phone}
                            Рейтинг: {rating}";

                            partnerCards.Add(card.Trim());
                        }
                    }
                }
            }

            string message = string.Join("\n\n", partnerCards);
            MessageBox.Show(message, "Список партнеров с скидками", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void button1_Click(object sender, EventArgs e)
        {
            // Проверяем, выбран ли партнер
            if (partnersDataGridView.SelectedRows.Count == 0)
            {
                MessageBox.Show("Пожалуйста, выберите партнера из списка.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Получаем ID выбранного партнера
            int partnerID = Convert.ToInt32(partnersDataGridView.SelectedRows[0].Cells["dataGridViewTextBoxColumn30"].Value);

            // Подключаемся к базе данных и получаем историю продаж для этого партнера
            string connectionString = @"Data Source=ADCLG1;Initial Catalog=Korgozha_MasterPol_1095;Integrated Security=True;Encrypt=False";

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                connection.Open();
                
                // Сначала считаем общее количество проданной продукции
                string queryTotalSales = @"
            SELECT SUM(s.Quantity) AS TotalQuantity
            FROM SalesHistory s
            WHERE s.PartnerID = @PartnerID";

                using (SqlCommand cmd = new SqlCommand(queryTotalSales, connection))
                {
                    cmd.Parameters.AddWithValue("@PartnerID", partnerID);
                    decimal totalQuantity = Convert.ToDecimal(cmd.ExecuteScalar());

                    // Определяем размер скидки
                    decimal discount = 0;
                    if (totalQuantity < 10000)
                        discount = 0;
                    else if (totalQuantity < 50000)
                        discount = 5;
                    else if (totalQuantity < 300000)
                        discount = 10;
                    else
                        discount = 15;

                    // Выводим сообщение о скидке
                    string message = $"Общее количество продаж: {totalQuantity}\n";
                    message += $"Индивидуальная скидка: {discount}%\n\n";

                    // Теперь выводим каждую продажу
                    string querySalesDetails = @"
                SELECT p.ProductName, s.Quantity, s.SaleDate
                FROM SalesHistory s
                JOIN Products p ON s.ProductID = p.ProductID
                WHERE s.PartnerID = @PartnerID
                ORDER BY s.SaleDate DESC";

                    using (SqlCommand cmdDetails = new SqlCommand(querySalesDetails, connection))
                    {
                        cmdDetails.Parameters.AddWithValue("@PartnerID", partnerID);
                        using (SqlDataReader reader = cmdDetails.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                message += $"Продукт: {reader["ProductName"]}, ";
                                message += $"Количество: {reader["Quantity"]}, ";
                                message += $"Дата: {reader["SaleDate"]}\n";
                            }
                        }
                    }

                    // Отображаем окно с информацией
                    MessageBox.Show(message, "История продаж и расчет скидки", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            // Проверка: выбран ли материал
            if (materialsDataGridView.SelectedRows.Count == 0)
            {
                MessageBox.Show("Пожалуйста, выберите материал из списка.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Получаем выбранный материал
            DataGridViewRow row = materialsDataGridView.SelectedRows[0];
            int materialTypeID = Convert.ToInt32(row.Cells["dataGridViewTextBoxColumn17"].Value);
            string materialName = row.Cells["dataGridViewTextBoxColumn19"].Value.ToString();
            string unitOfMeasure = row.Cells["dataGridViewTextBoxColumn22"].Value.ToString();

            // Задаём тестовые параметры (можно заменить на ввод пользователя)
            int productTypeID = 1;   // Например, "Ламинат"
            int productCount = 100;  // Количество продукции
            double param1 = 1.5;     // Длина (например, 1.5 м)
            double param2 = 0.2;     // Ширина (например, 0.2 м)

            // Создаём калькулятор
            string connectionString = @"Data Source=ADCLG1;Initial Catalog=Korgozha_MasterPol_1095;Integrated Security=True;Encrypt=False";
            MaterialCalculator calculator = new MaterialCalculator(connectionString);

            // Выполняем расчет
            int result = calculator.CalculateRequiredMaterial(productTypeID, materialTypeID, productCount, param1, param2);

            // Формируем сообщение
            if (result == -1)
            {
                MessageBox.Show(
                    "Ошибка: тип продукции или материала не найден, или данные некорректны.",
                    "Ошибка расчета",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
            else
            {
                string message = $"Для производства {productCount} единиц продукции:\n" +
                                 $"Тип продукции: ID {productTypeID}\n" +
                                 $"Тип материала: ID {materialTypeID} ({materialName})\n" +
                                 $"Единица измерения: {unitOfMeasure}\n" +
                                 $"Параметры: {param1} x {param2}\n" +
                                 $"Требуется материала: {result} единиц (с учетом брака)";

                MessageBox.Show(
                    message,
                    "Расчет материала",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );
            }
        }
    }
}
