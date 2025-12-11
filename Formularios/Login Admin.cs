using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Proyecto_Final.Formularios
{
    public partial class Login_Admin : Form
    {
        public Login_Admin()
        {
            InitializeComponent();
        }

        private void Login_Admin_Load(object sender, EventArgs e)
        {

        }

        private void BtnLogin_Click(object sender, EventArgs e)
        {
            Login loginUsersForm = new Login();
            loginUsersForm.Show();
            this.Hide(); // Oculta el formulario actual
            loginUsersForm.FormClosed += (s, args) => this.Close(); // Cierra completamente al cerrar el nuevo form
        }
    }
    
}
