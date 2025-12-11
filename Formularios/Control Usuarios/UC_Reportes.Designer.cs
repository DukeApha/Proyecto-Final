namespace Proyecto_Final.Formularios.Control_Usuarios
{
    partial class UC_Reportes
    {
        /// <summary> 
        /// Variable del diseñador necesaria.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary> 
        /// Limpiar los recursos que se estén usando.
        /// </summary>
        /// <param name="disposing">true si los recursos administrados se deben desechar; false en caso contrario.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Código generado por el Diseñador de componentes

        /// <summary> 
        /// Método necesario para admitir el Diseñador. No se puede modificar
        /// el contenido de este método con el editor de código.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(UC_Reportes));
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges1 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges2 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            flowLayoutPanel1 = new System.Windows.Forms.FlowLayoutPanel();
            PanelReportes = new System.Windows.Forms.Panel();
            label5 = new System.Windows.Forms.Label();
            BtnEnviarNoti = new Guna.UI2.WinForms.Guna2Button();
            label4 = new System.Windows.Forms.Label();
            label3 = new System.Windows.Forms.Label();
            label2 = new System.Windows.Forms.Label();
            label1 = new System.Windows.Forms.Label();
            pictureBox1 = new System.Windows.Forms.PictureBox();
            flowLayoutPanel1.SuspendLayout();
            PanelReportes.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // flowLayoutPanel1
            // 
            flowLayoutPanel1.BackColor = System.Drawing.Color.MediumPurple;
            flowLayoutPanel1.BackgroundImage = Properties.Resources.Fondo;
            flowLayoutPanel1.Controls.Add(PanelReportes);
            flowLayoutPanel1.FlowDirection = System.Windows.Forms.FlowDirection.TopDown;
            flowLayoutPanel1.ForeColor = System.Drawing.Color.Transparent;
            flowLayoutPanel1.Location = new System.Drawing.Point(3, 3);
            flowLayoutPanel1.Name = "flowLayoutPanel1";
            flowLayoutPanel1.Size = new System.Drawing.Size(1082, 717);
            flowLayoutPanel1.TabIndex = 6;
            // 
            // PanelReportes
            // 
            PanelReportes.BackColor = System.Drawing.Color.MediumSlateBlue;
            PanelReportes.BackgroundImage = (System.Drawing.Image)resources.GetObject("PanelReportes.BackgroundImage");
            PanelReportes.Controls.Add(label5);
            PanelReportes.Controls.Add(BtnEnviarNoti);
            PanelReportes.Controls.Add(label4);
            PanelReportes.Controls.Add(label3);
            PanelReportes.Controls.Add(label2);
            PanelReportes.Controls.Add(label1);
            PanelReportes.Controls.Add(pictureBox1);
            PanelReportes.Location = new System.Drawing.Point(3, 3);
            PanelReportes.Name = "PanelReportes";
            PanelReportes.Size = new System.Drawing.Size(1079, 121);
            PanelReportes.TabIndex = 0;
            // 
            // label5
            // 
            label5.BackColor = System.Drawing.Color.Transparent;
            label5.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
            label5.ForeColor = System.Drawing.Color.White;
            label5.Location = new System.Drawing.Point(435, 52);
            label5.Name = "label5";
            label5.Size = new System.Drawing.Size(99, 39);
            label5.TabIndex = 5;
            label5.Text = "Fecha";
            // 
            // BtnEnviarNoti
            // 
            BtnEnviarNoti.BackColor = System.Drawing.Color.Transparent;
            BtnEnviarNoti.BackgroundImage = (System.Drawing.Image)resources.GetObject("BtnEnviarNoti.BackgroundImage");
            BtnEnviarNoti.CustomizableEdges = customizableEdges1;
            BtnEnviarNoti.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            BtnEnviarNoti.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            BtnEnviarNoti.DisabledState.FillColor = System.Drawing.Color.FromArgb(169, 169, 169);
            BtnEnviarNoti.DisabledState.ForeColor = System.Drawing.Color.FromArgb(141, 141, 141);
            BtnEnviarNoti.FillColor = System.Drawing.Color.Transparent;
            BtnEnviarNoti.Font = new System.Drawing.Font("Segoe UI", 9F);
            BtnEnviarNoti.ForeColor = System.Drawing.Color.Transparent;
            BtnEnviarNoti.Location = new System.Drawing.Point(816, 31);
            BtnEnviarNoti.Name = "BtnEnviarNoti";
            BtnEnviarNoti.ShadowDecoration.CustomizableEdges = customizableEdges2;
            BtnEnviarNoti.Size = new System.Drawing.Size(241, 46);
            BtnEnviarNoti.TabIndex = 6;
            BtnEnviarNoti.Text = "guna2Button8";
            // 
            // label4
            // 
            label4.BackColor = System.Drawing.Color.Transparent;
            label4.Font = new System.Drawing.Font("Segoe UI", 10.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
            label4.ForeColor = System.Drawing.Color.White;
            label4.Location = new System.Drawing.Point(320, 52);
            label4.Name = "label4";
            label4.Size = new System.Drawing.Size(95, 39);
            label4.TabIndex = 4;
            label4.Text = "Estado";
            label4.Click += label4_Click;
            // 
            // label3
            // 
            label3.BackColor = System.Drawing.Color.Transparent;
            label3.Font = new System.Drawing.Font("Segoe UI Semibold", 10.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
            label3.ForeColor = System.Drawing.Color.White;
            label3.Location = new System.Drawing.Point(320, 13);
            label3.Name = "label3";
            label3.Size = new System.Drawing.Size(207, 39);
            label3.TabIndex = 3;
            label3.Text = "Tipo De Membresia";
            label3.Click += label3_Click;
            // 
            // label2
            // 
            label2.BackColor = System.Drawing.Color.Transparent;
            label2.Font = new System.Drawing.Font("Segoe UI Semibold", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
            label2.ForeColor = System.Drawing.Color.White;
            label2.Location = new System.Drawing.Point(91, 54);
            label2.Name = "label2";
            label2.Size = new System.Drawing.Size(223, 39);
            label2.TabIndex = 2;
            label2.Text = "Razon";
            label2.Click += label2_Click;
            // 
            // label1
            // 
            label1.BackColor = System.Drawing.Color.Transparent;
            label1.Font = new System.Drawing.Font("Segoe UI Semibold", 10.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
            label1.ForeColor = System.Drawing.Color.White;
            label1.Location = new System.Drawing.Point(91, 15);
            label1.Name = "label1";
            label1.Size = new System.Drawing.Size(223, 39);
            label1.TabIndex = 1;
            label1.Text = "Nombre de Cliente";
            // 
            // pictureBox1
            // 
            pictureBox1.BackColor = System.Drawing.Color.Transparent;
            pictureBox1.BackgroundImage = (System.Drawing.Image)resources.GetObject("pictureBox1.BackgroundImage");
            pictureBox1.Location = new System.Drawing.Point(4, 15);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new System.Drawing.Size(81, 78);
            pictureBox1.TabIndex = 0;
            pictureBox1.TabStop = false;
            // 
            // UC_Reportes
            // 
            AutoScaleDimensions = new System.Drawing.SizeF(8F, 20F);
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            BackColor = System.Drawing.Color.Transparent;
            BackgroundImage = Properties.Resources.Fondo;
            Controls.Add(flowLayoutPanel1);
            Name = "UC_Reportes";
            Size = new System.Drawing.Size(1088, 714);
            flowLayoutPanel1.ResumeLayout(false);
            PanelReportes.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
        }

        #endregion
        private System.Windows.Forms.FlowLayoutPanel flowLayoutPanel1;
        private System.Windows.Forms.Panel PanelReportes;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label5;
        private Guna.UI2.WinForms.Guna2Button BtnEnviarNoti;
    }
}
