using System;
using System.Data.OleDb;
using System.Windows.Forms;

namespace Платформа_для_фриланса
{
    public partial class ДобавитьПроект : Form
    {
        private readonly string clientLogin;
        private readonly string dbPath = @"C:\Users\donsk\Desktop\Платформа для фриланса\Платформа для фриланса\Платформа для фриланса\bin\Debug\database.accdb";


        public ДобавитьПроект(string login)
        {
            InitializeComponent();
            clientLogin = login;
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            string projectName = txtName.Text.Trim();
            string description = txtDescription.Text.Trim();
            string budgetText = txtBudget.Text.Trim();

            if (string.IsNullOrEmpty(projectName) || string.IsNullOrEmpty(description) || string.IsNullOrEmpty(budgetText))
            {
                MessageBox.Show("Заполните все поля");
                return;
            }

            if (!decimal.TryParse(budgetText, out decimal budget))
            {
                MessageBox.Show("Бюджет должен быть числом");
                return;
            }

            try
            {
                using (OleDbConnection con = new OleDbConnection($@"Provider=Microsoft.ACE.OLEDB.12.0;Data Source={dbPath};Persist Security Info=False;"))
                {
                    con.Open();
                    string query = "INSERT INTO Projects (ProjectName, Description, Budget, Status, Client, AssignedTo) VALUES (?, ?, ?, ?, ?, NULL)";
                    using (OleDbCommand cmd = new OleDbCommand(query, con))
                    {
                        cmd.Parameters.AddWithValue("?", projectName);
                        cmd.Parameters.AddWithValue("?", description);
                        cmd.Parameters.AddWithValue("?", budget);
                        cmd.Parameters.AddWithValue("?", "Открыт");
                        cmd.Parameters.AddWithValue("?", clientLogin); // заказчик
                        cmd.ExecuteNonQuery();
                    }
                }

                MessageBox.Show("Проект добавлен!");
                ClientOrders co = new ClientOrders(clientLogin);
                co.Show();
                this.Hide();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка: " + ex.Message);
            }
        }

        private void Bck_Click(object sender, EventArgs e)
        {
            Заказчик z = new Заказчик(clientLogin);
            z.Show();
            this.Hide();
        }

        private void ДобавитьПроект_Load(object sender, EventArgs e)
        {

        }

        private void txtName_TextChanged(object sender, EventArgs e)
        {

        }

        private void label4_Click(object sender, EventArgs e)
        {

        }

       
    }
}
