using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Text;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Ramirez.WP.Winforms.UserManager
{
    public partial class ListUserForm : Form
    {
        UserRepository repository = new UserRepository();
        public ListUserForm()
        {
            InitializeComponent();
            LoadUserToDataGridView();
        }
          private void LoadUserToDataGridView()
        { 

            List<User> users = repository.GetAll();
            dgViewUsers.DataSource = users;

        }

        private void button1_Click(object sender, EventArgs e)
        {

        }

        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {

        }

        private void dgViewUsers_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void ListUserForm_Load(object sender, EventArgs e)
        {
            MessageBox.Show(
                "Welcome to User Manager",
                "Greetings",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
        }

        private void btnNew_Click(object sender, EventArgs e)
        {
            AddUserForm addUserForm = new AddUserForm();
            addUserForm.ShowDialog();
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            LoadUserToDataGridView();
        }
    }
}
