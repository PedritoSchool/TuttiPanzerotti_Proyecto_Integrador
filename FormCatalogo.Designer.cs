namespace TuttiPanzerotti_Proyecto_Integrador
{
    partial class FormCatalogo
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormCatalogo));
            this.panel1 = new System.Windows.Forms.Panel();
            this.tableLayoutPanel1 = new System.Windows.Forms.TableLayoutPanel();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.button_RegistrarSabor = new System.Windows.Forms.Button();
            this.txtbox_BuscarSabor = new System.Windows.Forms.TextBox();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.groupBox3 = new System.Windows.Forms.GroupBox();
            this.label1 = new System.Windows.Forms.Label();
            this.txtbox_IngresarPrecioUnitarioEmpanadas = new System.Windows.Forms.TextBox();
            this.button_CancelarSabor = new System.Windows.Forms.Button();
            this.button_EliminarSabor = new System.Windows.Forms.Button();
            this.button_ModificarSabor = new System.Windows.Forms.Button();
            this.label9 = new System.Windows.Forms.Label();
            this.txtboxCantidadStockSabor = new System.Windows.Forms.TextBox();
            this.label11 = new System.Windows.Forms.Label();
            this.txtbox_costoUnitario_de_Elaboracion = new System.Windows.Forms.TextBox();
            this.label12 = new System.Windows.Forms.Label();
            this.txtbox_NombreSabor = new System.Windows.Forms.TextBox();
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.panel1.SuspendLayout();
            this.tableLayoutPanel1.SuspendLayout();
            this.groupBox1.SuspendLayout();
            this.groupBox2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.groupBox3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            this.SuspendLayout();
            // 
            // panel1
            // 
            this.panel1.Controls.Add(this.tableLayoutPanel1);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel1.Location = new System.Drawing.Point(0, 0);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(1149, 572);
            this.panel1.TabIndex = 13;
            // 
            // tableLayoutPanel1
            // 
            this.tableLayoutPanel1.ColumnCount = 2;
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 58.05048F));
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 41.94952F));
            this.tableLayoutPanel1.Controls.Add(this.groupBox1, 0, 0);
            this.tableLayoutPanel1.Controls.Add(this.groupBox2, 1, 0);
            this.tableLayoutPanel1.Controls.Add(this.groupBox3, 1, 1);
            this.tableLayoutPanel1.Controls.Add(this.dataGridView1, 0, 1);
            this.tableLayoutPanel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutPanel1.Location = new System.Drawing.Point(0, 0);
            this.tableLayoutPanel1.Name = "tableLayoutPanel1";
            this.tableLayoutPanel1.RowCount = 2;
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 34.79021F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 65.20979F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 20F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 20F));
            this.tableLayoutPanel1.Size = new System.Drawing.Size(1149, 572);
            this.tableLayoutPanel1.TabIndex = 0;
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.txtbox_BuscarSabor);
            this.groupBox1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.groupBox1.Location = new System.Drawing.Point(3, 3);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(661, 193);
            this.groupBox1.TabIndex = 0;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Sabores";
            // 
            // button_RegistrarSabor
            // 
            this.button_RegistrarSabor.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(191)))), ((int)(((byte)(18)))));
            this.button_RegistrarSabor.Location = new System.Drawing.Point(133, 177);
            this.button_RegistrarSabor.Name = "button_RegistrarSabor";
            this.button_RegistrarSabor.Size = new System.Drawing.Size(168, 47);
            this.button_RegistrarSabor.TabIndex = 23;
            this.button_RegistrarSabor.Text = "Crear";
            this.button_RegistrarSabor.UseVisualStyleBackColor = false;
            this.button_RegistrarSabor.Click += new System.EventHandler(this.button_RegistrarSabor_Click);
            // 
            // txtbox_BuscarSabor
            // 
            this.txtbox_BuscarSabor.Location = new System.Drawing.Point(9, 39);
            this.txtbox_BuscarSabor.Name = "txtbox_BuscarSabor";
            this.txtbox_BuscarSabor.Size = new System.Drawing.Size(633, 26);
            this.txtbox_BuscarSabor.TabIndex = 0;
            // 
            // groupBox2
            // 
            this.groupBox2.Controls.Add(this.pictureBox1);
            this.groupBox2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.groupBox2.Location = new System.Drawing.Point(670, 3);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new System.Drawing.Size(476, 193);
            this.groupBox2.TabIndex = 1;
            this.groupBox2.TabStop = false;
            // 
            // pictureBox1
            // 
            this.pictureBox1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pictureBox1.Image = ((System.Drawing.Image)(resources.GetObject("pictureBox1.Image")));
            this.pictureBox1.Location = new System.Drawing.Point(3, 22);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(470, 168);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBox1.TabIndex = 0;
            this.pictureBox1.TabStop = false;
            // 
            // groupBox3
            // 
            this.groupBox3.Controls.Add(this.button_RegistrarSabor);
            this.groupBox3.Controls.Add(this.label1);
            this.groupBox3.Controls.Add(this.txtbox_IngresarPrecioUnitarioEmpanadas);
            this.groupBox3.Controls.Add(this.button_CancelarSabor);
            this.groupBox3.Controls.Add(this.button_EliminarSabor);
            this.groupBox3.Controls.Add(this.button_ModificarSabor);
            this.groupBox3.Controls.Add(this.label9);
            this.groupBox3.Controls.Add(this.txtboxCantidadStockSabor);
            this.groupBox3.Controls.Add(this.label11);
            this.groupBox3.Controls.Add(this.txtbox_costoUnitario_de_Elaboracion);
            this.groupBox3.Controls.Add(this.label12);
            this.groupBox3.Controls.Add(this.txtbox_NombreSabor);
            this.groupBox3.Dock = System.Windows.Forms.DockStyle.Fill;
            this.groupBox3.Location = new System.Drawing.Point(670, 202);
            this.groupBox3.Name = "groupBox3";
            this.groupBox3.Size = new System.Drawing.Size(476, 367);
            this.groupBox3.TabIndex = 2;
            this.groupBox3.TabStop = false;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(6, 135);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(274, 20);
            this.label1.TabIndex = 26;
            this.label1.Text = "Ingrese Precio Unitario (Empanadas):";
            // 
            // txtbox_IngresarPrecioUnitarioEmpanadas
            // 
            this.txtbox_IngresarPrecioUnitarioEmpanadas.Location = new System.Drawing.Point(280, 135);
            this.txtbox_IngresarPrecioUnitarioEmpanadas.Name = "txtbox_IngresarPrecioUnitarioEmpanadas";
            this.txtbox_IngresarPrecioUnitarioEmpanadas.Size = new System.Drawing.Size(168, 26);
            this.txtbox_IngresarPrecioUnitarioEmpanadas.TabIndex = 25;
            // 
            // button_CancelarSabor
            // 
            this.button_CancelarSabor.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(191)))), ((int)(((byte)(18)))));
            this.button_CancelarSabor.Location = new System.Drawing.Point(133, 360);
            this.button_CancelarSabor.Name = "button_CancelarSabor";
            this.button_CancelarSabor.Size = new System.Drawing.Size(168, 47);
            this.button_CancelarSabor.TabIndex = 24;
            this.button_CancelarSabor.Text = "Cancelar";
            this.button_CancelarSabor.UseVisualStyleBackColor = false;
            // 
            // button_EliminarSabor
            // 
            this.button_EliminarSabor.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(191)))), ((int)(((byte)(18)))));
            this.button_EliminarSabor.Location = new System.Drawing.Point(133, 296);
            this.button_EliminarSabor.Name = "button_EliminarSabor";
            this.button_EliminarSabor.Size = new System.Drawing.Size(168, 47);
            this.button_EliminarSabor.TabIndex = 23;
            this.button_EliminarSabor.Text = "Eliminar";
            this.button_EliminarSabor.UseVisualStyleBackColor = false;
            // 
            // button_ModificarSabor
            // 
            this.button_ModificarSabor.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(191)))), ((int)(((byte)(18)))));
            this.button_ModificarSabor.Location = new System.Drawing.Point(133, 230);
            this.button_ModificarSabor.Name = "button_ModificarSabor";
            this.button_ModificarSabor.Size = new System.Drawing.Size(168, 47);
            this.button_ModificarSabor.TabIndex = 22;
            this.button_ModificarSabor.Text = "Modificar";
            this.button_ModificarSabor.UseVisualStyleBackColor = false;
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Location = new System.Drawing.Point(10, 106);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(210, 20);
            this.label9.TabIndex = 21;
            this.label9.Text = "Cantidad de stock del sabor:";
            // 
            // txtboxCantidadStockSabor
            // 
            this.txtboxCantidadStockSabor.Location = new System.Drawing.Point(238, 103);
            this.txtboxCantidadStockSabor.Name = "txtboxCantidadStockSabor";
            this.txtboxCantidadStockSabor.Size = new System.Drawing.Size(210, 26);
            this.txtboxCantidadStockSabor.TabIndex = 20;
            // 
            // label11
            // 
            this.label11.AutoSize = true;
            this.label11.Location = new System.Drawing.Point(12, 72);
            this.label11.Name = "label11";
            this.label11.Size = new System.Drawing.Size(219, 20);
            this.label11.TabIndex = 19;
            this.label11.Text = "Costo unitario de elaboración:";
            // 
            // txtbox_costoUnitario_de_Elaboracion
            // 
            this.txtbox_costoUnitario_de_Elaboracion.Location = new System.Drawing.Point(238, 67);
            this.txtbox_costoUnitario_de_Elaboracion.Name = "txtbox_costoUnitario_de_Elaboracion";
            this.txtbox_costoUnitario_de_Elaboracion.Size = new System.Drawing.Size(210, 26);
            this.txtbox_costoUnitario_de_Elaboracion.TabIndex = 18;
            this.txtbox_costoUnitario_de_Elaboracion.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtbox_costoUnitario_de_Elaboracion_KeyPress);
            // 
            // label12
            // 
            this.label12.AutoSize = true;
            this.label12.Location = new System.Drawing.Point(19, 37);
            this.label12.Name = "label12";
            this.label12.Size = new System.Drawing.Size(138, 20);
            this.label12.TabIndex = 17;
            this.label12.Text = "Nombre del sabor:";
            // 
            // txtbox_NombreSabor
            // 
            this.txtbox_NombreSabor.Location = new System.Drawing.Point(172, 34);
            this.txtbox_NombreSabor.Name = "txtbox_NombreSabor";
            this.txtbox_NombreSabor.Size = new System.Drawing.Size(276, 26);
            this.txtbox_NombreSabor.TabIndex = 16;
            this.txtbox_NombreSabor.TextChanged += new System.EventHandler(this.button_RegistrarSabor_Click);
            this.txtbox_NombreSabor.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtbox_NombreSabor_KeyPress);
            // 
            // dataGridView1
            // 
            this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dataGridView1.Location = new System.Drawing.Point(3, 202);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.ReadOnly = true;
            this.dataGridView1.RowHeadersWidth = 62;
            this.dataGridView1.RowTemplate.Height = 28;
            this.dataGridView1.Size = new System.Drawing.Size(661, 367);
            this.dataGridView1.TabIndex = 3;
            // 
            // FormCatalogo
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.Control;
            this.ClientSize = new System.Drawing.Size(1149, 572);
            this.Controls.Add(this.panel1);
            this.Name = "FormCatalogo";
            this.Text = "FormCatalogo";
            this.panel1.ResumeLayout(false);
            this.tableLayoutPanel1.ResumeLayout(false);
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.groupBox2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.groupBox3.ResumeLayout(false);
            this.groupBox3.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel1;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.TextBox txtbox_BuscarSabor;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.GroupBox groupBox3;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.TextBox txtboxCantidadStockSabor;
        private System.Windows.Forms.Label label11;
        private System.Windows.Forms.TextBox txtbox_costoUnitario_de_Elaboracion;
        private System.Windows.Forms.Label label12;
        private System.Windows.Forms.TextBox txtbox_NombreSabor;
        private System.Windows.Forms.DataGridView dataGridView1;
        private System.Windows.Forms.Button button_CancelarSabor;
        private System.Windows.Forms.Button button_EliminarSabor;
        private System.Windows.Forms.Button button_ModificarSabor;
        private System.Windows.Forms.Button button_RegistrarSabor;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox txtbox_IngresarPrecioUnitarioEmpanadas;
    }
}