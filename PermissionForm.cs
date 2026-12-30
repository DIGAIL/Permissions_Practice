using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Permission_Practice
{
    public partial class PermissionForm : Form
    {
        public PermissionForm()
        {
            InitializeComponent();
        }

        private void tbSearch_TextChanged(object sender, EventArgs e)
        {
            User user = User.GetUserByUser(tbSearch.Text);
            dgvUser.DataSource = null;
            dgvUser.DataSource = new List<User> { user };
            dgvUser.Columns["UserID"].Visible = false;
            dgvUser.Columns["PasswordHash"].Visible = false;
            dgvUser.Columns["IsActive"].Visible = false;
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            
        }

        private void button1_Click(object sender, EventArgs e)
        {
            UserListForm userListForm = new UserListForm();
            userListForm.ShowDialog();
        }
    }
}
