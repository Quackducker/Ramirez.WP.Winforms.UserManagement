using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;


namespace Ramirez.WP.Winforms.UserManager
{
    public partial class AddUserForm : Form
    {
        public AddUserForm()
        {
            InitializeComponent();
        }
        private void btnSave_Click(object sender, EventArgs e)
        {
            string fullName = txtFullName.Text;
            string username = txtUserName.Text;
            string password = txtPassword.Text;

            if (string.IsNullOrWhiteSpace(fullName)
                || string.IsNullOrWhiteSpace(username)
                || string.IsNullOrWhiteSpace(password))
            {
                MessageBox.Show("Error!", "Incorrect Input",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            else
            {
                User userToSave = new User();
                userToSave.UserName = username;
                userToSave.FullName = fullName;
                userToSave.Password = password;
                    
                UserRepository repository = new UserRepository();
                bool isSaved = repository.Add(userToSave);
                if (isSaved) 
                {
                    MessageBox.Show("Saved!", "Successfuly", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }

            }
        }

    }
}
