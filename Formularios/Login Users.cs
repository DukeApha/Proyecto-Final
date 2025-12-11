using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Proyecto_Final.Formularios;

namespace Proyecto_Final
{
    public partial class Login : Form
    {
        public Login()
        {
            InitializeComponent();
        }

 

        private void btnAdmin_Click_1(object sender, EventArgs e)
        {
            Login_Admin loginAdminForm = new Login_Admin();
            loginAdminForm.Show();
            this.Hide(); // Oculta el formulario actual
            loginAdminForm.FormClosed += (s, args) => this.Close(); // Cierra completamente al cerrar el nuevo form
        }
    }
}
