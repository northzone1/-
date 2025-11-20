using System;
using System.Windows.Forms;

namespace Платформа_для_фриланса
{
    public partial class Заказчик : Form
    {
        private readonly string currentLogin;

        public Заказчик(string login)
        {
            InitializeComponent();
            currentLogin = login;
        }

        private void btnAddProject_Click(object sender, EventArgs e)
        {
            ДобавитьПроект add = new ДобавитьПроект(currentLogin);
            add.Show();
            this.Hide();
        }

        private void btnMyOrders_Click(object sender, EventArgs e)
        {
            ClientOrders co = new ClientOrders(currentLogin);
            co.Show();
            this.Hide();
        }

        private void Заказчик_Load(object sender, EventArgs e)
        {

        }
    }
}
