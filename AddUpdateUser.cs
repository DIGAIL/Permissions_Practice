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
    public partial class AddUpdateUser : Form
    {
        int _UserID;
        User user = new User();
        public AddUpdateUser(int UserID)
        {
            InitializeComponent();
            _UserID = UserID;
        }
        private void LoadData()
        {
            if (_UserID==-1)
            {
                user = new User();
                user.UserID = -1;
                lblAddOrUpdate.Text = "Add New User Screen . ";
                return;
            }
            else
            {
                user = User.GetUserByID(_UserID);
                if (user == null)

                {
                    MessageBox.Show("This form will close becuse no data access");
                    this.Close();
                }
                else
                {
                    lblAddOrUpdate.Text = "Update User with ID. " + user.UserID.ToString();
                    //tbUserID.Text = user.UserID.ToString();
                    tbUserName.Text = user.UserName;
                    tbPassword.Text = user.PasswordHash;
                    cmbStatus.SelectedIndex = Convert.ToInt32(user.IsActive);
                    
                    //need to update it to boolean
                }

                lblAddOrUpdate.Text = "Update User with ID. " + _UserID;
                //tbUserID.Text = user.UserID.ToString();
            }

        }
        private void Save()
        {
            if (!String.IsNullOrWhiteSpace(tbUserName.Text))
            {
                user.UserName = tbUserName.Text;
            }
            else
            {
                MessageBox.Show("Incorrect User Name");
                return;
            }
            if (!string.IsNullOrWhiteSpace(tbPassword.Text))
            {
                user.PasswordHash = tbPassword.Text;
            }
            else
            {
                MessageBox.Show("Incorrect Password");
                return;
            }
            
            if (cmbStatus.SelectedIndex != null)
            {
                user.IsActive = Convert.ToBoolean(cmbStatus.SelectedIndex);
            }
            else
            {
                MessageBox.Show("Incorrect Status");
                return;
            }
            if (user.Save())
            {
                MessageBox.Show(" User saved successfully");
            }
            else
            {
                MessageBox.Show("User not Saved");
            }
            lblAddOrUpdate.Text = "Update User with ID. " + user.UserID.ToString();
            //tbUserID.Text = user.UserID.ToString();
            //int.TryParse(lblUserID.Text, out int ID);
            //author.UserID = ID;

        }
        private void btnSave_Click(object sender, EventArgs e)
        {

            
        }
        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.Close();
        }
        private void button1_Click(object sender, EventArgs e)
        {
            LoadData();
        }

        private void AddUpdateUser_Load(object sender, EventArgs e)
        {
            LoadData();
        }

        private void btnSave_Click_1(object sender, EventArgs e)
        {
            Save();
        }

        private void btnCancel_Click_1(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
