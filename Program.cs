using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

using System.Threading.Tasks;

namespace Permission_Practice
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {

            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new PermissionForm());
        }

        //PermissionForm permissionForm = new PermissionForm();
        //permissionForm.ShowDialog();
    }
}
