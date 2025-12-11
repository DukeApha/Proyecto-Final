namespace Proyecto_Final.Formularios.Control_Usuarios
{
    partial class UC_Usuarios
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(UC_Usuarios));
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges3 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges4 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle4 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle5 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle6 = new System.Windows.Forms.DataGridViewCellStyle();
            label1 = new System.Windows.Forms.Label();
            txtUsuarios = new Guna.UI2.WinForms.Guna2TextBox();
            DGVUsuarios = new Guna.UI2.WinForms.Guna2DataGridView();
            pictureBox1 = new System.Windows.Forms.PictureBox();
            pictureBox2 = new System.Windows.Forms.PictureBox();
            ((System.ComponentModel.ISupportInitialize)DGVUsuarios).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.BackColor = System.Drawing.Color.Transparent;
            label1.Image = (System.Drawing.Image)resources.GetObject("label1.Image");
            label1.Location = new System.Drawing.Point(3, 0);
            label1.Name = "label1";
            label1.Size = new System.Drawing.Size(1113, 136);
            label1.TabIndex = 5;
            // 
            // txtUsuarios
            // 
            txtUsuarios.BackColor = System.Drawing.Color.Transparent;
            txtUsuarios.BorderColor = System.Drawing.Color.LightGray;
            txtUsuarios.BorderRadius = 10;
            txtUsuarios.BorderStyle = System.Drawing.Drawing2D.DashStyle.Custom;
            txtUsuarios.CustomizableEdges = customizableEdges3;
            txtUsuarios.DefaultText = "";
            txtUsuarios.DisabledState.BorderColor = System.Drawing.Color.FromArgb(208, 208, 208);
            txtUsuarios.DisabledState.FillColor = System.Drawing.Color.FromArgb(226, 226, 226);
            txtUsuarios.DisabledState.ForeColor = System.Drawing.Color.FromArgb(138, 138, 138);
            txtUsuarios.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(138, 138, 138);
            txtUsuarios.FocusedState.BorderColor = System.Drawing.Color.FromArgb(94, 148, 255);
            txtUsuarios.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
            txtUsuarios.ForeColor = System.Drawing.Color.Black;
            txtUsuarios.HoverState.BorderColor = System.Drawing.Color.FromArgb(94, 148, 255);
            txtUsuarios.Location = new System.Drawing.Point(107, 71);
            txtUsuarios.Margin = new System.Windows.Forms.Padding(4, 6, 4, 6);
            txtUsuarios.Name = "txtUsuarios";
            txtUsuarios.PlaceholderText = "Search User..";
            txtUsuarios.SelectedText = "";
            txtUsuarios.ShadowDecoration.CustomizableEdges = customizableEdges4;
            txtUsuarios.Size = new System.Drawing.Size(501, 51);
            txtUsuarios.TabIndex = 17;
            // 
            // DGVUsuarios
            // 
            dataGridViewCellStyle4.BackColor = System.Drawing.Color.White;
            DGVUsuarios.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle4;
            DGVUsuarios.BackgroundColor = System.Drawing.Color.MediumPurple;
            dataGridViewCellStyle5.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle5.BackColor = System.Drawing.Color.FromArgb(100, 88, 255);
            dataGridViewCellStyle5.Font = new System.Drawing.Font("Segoe UI", 9F);
            dataGridViewCellStyle5.ForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle5.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle5.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle5.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            DGVUsuarios.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle5;
            DGVUsuarios.ColumnHeadersHeight = 4;
            DGVUsuarios.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.EnableResizing;
            dataGridViewCellStyle6.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle6.BackColor = System.Drawing.Color.White;
            dataGridViewCellStyle6.Font = new System.Drawing.Font("Segoe UI", 9F);
            dataGridViewCellStyle6.ForeColor = System.Drawing.Color.FromArgb(71, 69, 94);
            dataGridViewCellStyle6.SelectionBackColor = System.Drawing.Color.FromArgb(231, 229, 255);
            dataGridViewCellStyle6.SelectionForeColor = System.Drawing.Color.FromArgb(71, 69, 94);
            dataGridViewCellStyle6.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            DGVUsuarios.DefaultCellStyle = dataGridViewCellStyle6;
            DGVUsuarios.GridColor = System.Drawing.Color.FromArgb(231, 229, 255);
            DGVUsuarios.Location = new System.Drawing.Point(39, 158);
            DGVUsuarios.Name = "DGVUsuarios";
            DGVUsuarios.RowHeadersVisible = false;
            DGVUsuarios.RowHeadersWidth = 51;
            DGVUsuarios.Size = new System.Drawing.Size(1035, 477);
            DGVUsuarios.TabIndex = 18;
            DGVUsuarios.ThemeStyle.AlternatingRowsStyle.BackColor = System.Drawing.Color.White;
            DGVUsuarios.ThemeStyle.AlternatingRowsStyle.Font = null;
            DGVUsuarios.ThemeStyle.AlternatingRowsStyle.ForeColor = System.Drawing.Color.Empty;
            DGVUsuarios.ThemeStyle.AlternatingRowsStyle.SelectionBackColor = System.Drawing.Color.Empty;
            DGVUsuarios.ThemeStyle.AlternatingRowsStyle.SelectionForeColor = System.Drawing.Color.Empty;
            DGVUsuarios.ThemeStyle.BackColor = System.Drawing.Color.MediumPurple;
            DGVUsuarios.ThemeStyle.GridColor = System.Drawing.Color.FromArgb(231, 229, 255);
            DGVUsuarios.ThemeStyle.HeaderStyle.BackColor = System.Drawing.Color.FromArgb(100, 88, 255);
            DGVUsuarios.ThemeStyle.HeaderStyle.BorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            DGVUsuarios.ThemeStyle.HeaderStyle.Font = new System.Drawing.Font("Segoe UI", 9F);
            DGVUsuarios.ThemeStyle.HeaderStyle.ForeColor = System.Drawing.Color.White;
            DGVUsuarios.ThemeStyle.HeaderStyle.HeaightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.EnableResizing;
            DGVUsuarios.ThemeStyle.HeaderStyle.Height = 4;
            DGVUsuarios.ThemeStyle.ReadOnly = false;
            DGVUsuarios.ThemeStyle.RowsStyle.BackColor = System.Drawing.Color.White;
            DGVUsuarios.ThemeStyle.RowsStyle.BorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
            DGVUsuarios.ThemeStyle.RowsStyle.Font = new System.Drawing.Font("Segoe UI", 9F);
            DGVUsuarios.ThemeStyle.RowsStyle.ForeColor = System.Drawing.Color.FromArgb(71, 69, 94);
            DGVUsuarios.ThemeStyle.RowsStyle.Height = 29;
            DGVUsuarios.ThemeStyle.RowsStyle.SelectionBackColor = System.Drawing.Color.FromArgb(231, 229, 255);
            DGVUsuarios.ThemeStyle.RowsStyle.SelectionForeColor = System.Drawing.Color.FromArgb(71, 69, 94);
            // 
            // pictureBox1
            // 
            pictureBox1.BackgroundImage = (System.Drawing.Image)resources.GetObject("pictureBox1.BackgroundImage");
            pictureBox1.Image = Properties.Resources.GymGate;
            pictureBox1.Location = new System.Drawing.Point(853, 3);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new System.Drawing.Size(263, 62);
            pictureBox1.TabIndex = 19;
            pictureBox1.TabStop = false;
            // 
            // pictureBox2
            // 
            pictureBox2.BackgroundImage = (System.Drawing.Image)resources.GetObject("pictureBox2.BackgroundImage");
            pictureBox2.Image = (System.Drawing.Image)resources.GetObject("pictureBox2.Image");
            pictureBox2.Location = new System.Drawing.Point(636, 80);
            pictureBox2.Name = "pictureBox2";
            pictureBox2.Size = new System.Drawing.Size(119, 42);
            pictureBox2.TabIndex = 20;
            pictureBox2.TabStop = false;
            // 
            // UC_Usuarios
            // 
            AutoScaleDimensions = new System.Drawing.SizeF(8F, 20F);
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            BackColor = System.Drawing.Color.Transparent;
            BackgroundImage = Properties.Resources.Fondo;
            Controls.Add(pictureBox2);
            Controls.Add(pictureBox1);
            Controls.Add(DGVUsuarios);
            Controls.Add(txtUsuarios);
            Controls.Add(label1);
            Name = "UC_Usuarios";
            Size = new System.Drawing.Size(1116, 723);
            ((System.ComponentModel.ISupportInitialize)DGVUsuarios).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).EndInit();
            ResumeLayout(false);
        }

        #endregion
        private System.Windows.Forms.Label label1;
        private Guna.UI2.WinForms.Guna2TextBox txtUsuarios;
        private Guna.UI2.WinForms.Guna2DataGridView DGVUsuarios;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.PictureBox pictureBox2;
    }
}
