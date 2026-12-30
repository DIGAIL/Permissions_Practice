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
    public partial class UserListForm : Form
    {
        public UserListForm()
        {
            InitializeComponent();
        }
        private void LoadUsers()
        {
            dgvUserList.DataSource = User.GetAllUser();
        }
        private void button1_Click(object sender, EventArgs e)
        {
            AddUpdateUser addUpdate = new AddUpdateUser(-1);
            addUpdate.ShowDialog();
            LoadUsers();
        }

        private void dgvUserList_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            //dgvUserList.DataSource = null;
            LoadUsers();
        }

        private void UserListForm_Load(object sender, EventArgs e)
        {

            dgvUserList.DataSource = User.GetAllUser();
        }

        private void tbSearch_TextChanged(object sender, EventArgs e)
        {
            //dgvUserList.DataSource = null;
            if (!int.TryParse(tbSearch.Text, out int ID))
            {
                LoadUsers();
            }
            else
            {
                User user = User.GetUserByID(ID);
                if (user != null)
                {
                    dgvUserList.DataSource = new List<User> { user };
                }
                else
                {

                    dgvUserList.DataSource = null;
                }
            }

        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(tbSearch.Text, out int ID))
            {
                MessageBox.Show("Incorrect User ID");
            }
            else
            {
                AddUpdateUser addUpdate = new AddUpdateUser(ID);
                addUpdate.ShowDialog();
                LoadUsers();
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(tbSearch.Text, out int ID))
            {
                MessageBox.Show("Incorrect User ID");
            }
            else
            {
                if(MessageBox.Show("are you sure to delete this user", "Confirm", MessageBoxButtons.OKCancel,MessageBoxIcon.Question)==DialogResult.OK)
                if (User.DeleteUser(ID))
                {
                    MessageBox.Show(" User Deleted Successfully");
                        LoadUsers();
                }
                else
                {
                    MessageBox.Show(" Deleted Failed");
                }

            }
        }
    }
}
