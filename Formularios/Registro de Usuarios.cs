using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Proyecto_Final.Formularios.Control_Usuarios;

namespace Proyecto_Final.Formularios
{
    public partial class Registro_de_Usuarios : Form
    {

        UC_Clientes ucClientes = new UC_Clientes();
        UC_Usuarios ucUsuarios = new UC_Usuarios();
        UC_Reportes ucReportes = new UC_Reportes();
        public Registro_de_Usuarios()
        {
            InitializeComponent();
        }


        private void Registro_de_Usuarios_Load(object sender, EventArgs e)
        {

        }

        private void AbrirUserControl(UserControl uc)
        {
            panelContenedor.Controls.Clear();
            uc.Dock = DockStyle.Fill;
            panelContenedor.Controls.Add(uc);
            uc.BringToFront();
        }

        private void ActivarBoton(Guna.UI2.WinForms.Guna2Button botonActivo)
        {
            foreach (Control control in guna2CustomGradientPanel1.Controls) // panelMenu es donde están todos los botones
            {
                if (control is Guna.UI2.WinForms.Guna2Button boton)
                {
                    // Restaurar estilo original
                    boton.FillColor = Color.FromArgb(34, 36, 49); // Color fondo normal
                    boton.ForeColor = Color.White;
                    boton.ImageSize = new Size(24, 24);
                }
            }

            // Estilo botón activo
            botonActivo.FillColor = Color.MediumPurple; // Cambia el color como tú prefieras
            botonActivo.ForeColor = Color.White;
            botonActivo.ImageSize = new Size(28, 28); // Resalta un poco más
        }



        // FUNCIONES DE BOTONES!
        private void btnClientes_Click(object sender, EventArgs e)
        {
           // ActivarBoton(btnClientes);
            AbrirUserControl(ucClientes);
        }

        private void btnUsers_Click(object sender, EventArgs e)
        {
            //ActivarBoton(btnUsers);
            AbrirUserControl(ucUsuarios);
        }

        private void BtnReport_Click(object sender, EventArgs e)
        {
           // ActivarBoton(BtnReport);
            AbrirUserControl(ucReportes);
        }

        



    }
}
