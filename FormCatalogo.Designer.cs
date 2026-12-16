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
            this.tableLayoutPanel1 = new System.Windows.Forms.TableLayoutPanel();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.txtbox_BuscarSabor = new System.Windows.Forms.TextBox();
            this.tableLayoutPanel2 = new System.Windows.Forms.TableLayoutPanel();
            this.tableLayoutPanel3 = new System.Windows.Forms.TableLayoutPanel();
            this.button_ModificarSabor = new System.Windows.Forms.Button();
            this.button_EliminarSabor = new System.Windows.Forms.Button();
            this.button_CancelarSabor = new System.Windows.Forms.Button();
            this.button_RegistrarSabor = new System.Windows.Forms.Button();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.tableLayoutPanel4 = new System.Windows.Forms.TableLayoutPanel();
            this.txtbox_NombreSabor = new System.Windows.Forms.TextBox();
            this.label12 = new System.Windows.Forms.Label();
            this.cantidad_sabor_Estetico = new System.Windows.Forms.Label();
            this.txtboxCantidadStockSabor = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.txtbox_IngresarPrecioUnitarioEmpanadas = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.radioButton_Si_PrecioUnitario = new System.Windows.Forms.RadioButton();
            this.radioButton_No_PrecioUnitario = new System.Windows.Forms.RadioButton();
            this.txtbox_costoUnitario_de_Elaboracion = new System.Windows.Forms.TextBox();
            this.label11 = new System.Windows.Forms.Label();
            this.tableLayoutPanel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            this.groupBox1.SuspendLayout();
            this.tableLayoutPanel2.SuspendLayout();
            this.tableLayoutPanel3.SuspendLayout();
            this.groupBox2.SuspendLayout();
            this.tableLayoutPanel4.SuspendLayout();
            this.SuspendLayout();
            // 
            // tableLayoutPanel1
            // 
            this.tableLayoutPanel1.ColumnCount = 2;
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 45F));
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 55F));
            this.tableLayoutPanel1.Controls.Add(this.pictureBox1, 1, 0);
            this.tableLayoutPanel1.Controls.Add(this.dataGridView1, 0, 1);
            this.tableLayoutPanel1.Controls.Add(this.groupBox1, 0, 0);
            this.tableLayoutPanel1.Controls.Add(this.tableLayoutPanel2, 1, 1);
            this.tableLayoutPanel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutPanel1.Location = new System.Drawing.Point(0, 0);
            this.tableLayoutPanel1.Name = "tableLayoutPanel1";
            this.tableLayoutPanel1.RowCount = 2;
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 140F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 20F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 20F));
            this.tableLayoutPanel1.Size = new System.Drawing.Size(1273, 742);
            this.tableLayoutPanel1.TabIndex = 0;
            // 
            // pictureBox1
            // 
            this.pictureBox1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pictureBox1.Image = ((System.Drawing.Image)(resources.GetObject("pictureBox1.Image")));
            this.pictureBox1.Location = new System.Drawing.Point(575, 3);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(695, 134);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBox1.TabIndex = 2;
            this.pictureBox1.TabStop = false;
            // 
            // dataGridView1
            // 
            this.dataGridView1.AllowUserToAddRows = false;
            this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dataGridView1.Location = new System.Drawing.Point(3, 143);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.ReadOnly = true;
            this.dataGridView1.RowHeadersWidth = 62;
            this.dataGridView1.RowTemplate.Height = 28;
            this.dataGridView1.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dataGridView1.Size = new System.Drawing.Size(566, 596);
            this.dataGridView1.TabIndex = 0;
            this.dataGridView1.CellDoubleClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridView1_CellDoubleClick);
            this.dataGridView1.DataBindingComplete += new System.Windows.Forms.DataGridViewBindingCompleteEventHandler(this.dataGridView1_DataBindingComplete);
            // 
            // groupBox1
            // 
            this.groupBox1.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.groupBox1.Controls.Add(this.txtbox_BuscarSabor);
            this.groupBox1.Location = new System.Drawing.Point(3, 3);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(566, 134);
            this.groupBox1.TabIndex = 1;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Buscar Sabor";
            // 
            // txtbox_BuscarSabor
            // 
            this.txtbox_BuscarSabor.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.txtbox_BuscarSabor.Location = new System.Drawing.Point(9, 55);
            this.txtbox_BuscarSabor.Name = "txtbox_BuscarSabor";
            this.txtbox_BuscarSabor.Size = new System.Drawing.Size(286, 26);
            this.txtbox_BuscarSabor.TabIndex = 1;
            this.txtbox_BuscarSabor.Tag = "NoLimpiar";
            this.txtbox_BuscarSabor.TextChanged += new System.EventHandler(this.txtbox_BuscarSabor_TextChanged);
            // 
            // tableLayoutPanel2
            // 
            this.tableLayoutPanel2.ColumnCount = 1;
            this.tableLayoutPanel2.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel2.Controls.Add(this.tableLayoutPanel3, 0, 1);
            this.tableLayoutPanel2.Controls.Add(this.groupBox2, 0, 0);
            this.tableLayoutPanel2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutPanel2.Location = new System.Drawing.Point(575, 143);
            this.tableLayoutPanel2.Name = "tableLayoutPanel2";
            this.tableLayoutPanel2.RowCount = 3;
            this.tableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 140F));
            this.tableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 20F));
            this.tableLayoutPanel2.Size = new System.Drawing.Size(695, 596);
            this.tableLayoutPanel2.TabIndex = 3;
            // 
            // tableLayoutPanel3
            // 
            this.tableLayoutPanel3.ColumnCount = 4;
            this.tableLayoutPanel3.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.tableLayoutPanel3.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.tableLayoutPanel3.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.tableLayoutPanel3.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.tableLayoutPanel3.Controls.Add(this.button_ModificarSabor, 1, 0);
            this.tableLayoutPanel3.Controls.Add(this.button_EliminarSabor, 3, 0);
            this.tableLayoutPanel3.Controls.Add(this.button_CancelarSabor, 2, 0);
            this.tableLayoutPanel3.Controls.Add(this.button_RegistrarSabor, 0, 0);
            this.tableLayoutPanel3.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.tableLayoutPanel3.Location = new System.Drawing.Point(3, 519);
            this.tableLayoutPanel3.MaximumSize = new System.Drawing.Size(0, 60);
            this.tableLayoutPanel3.Name = "tableLayoutPanel3";
            this.tableLayoutPanel3.RowCount = 1;
            this.tableLayoutPanel3.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel3.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 54F));
            this.tableLayoutPanel3.Size = new System.Drawing.Size(689, 54);
            this.tableLayoutPanel3.TabIndex = 1;
            // 
            // button_ModificarSabor
            // 
            this.button_ModificarSabor.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(191)))), ((int)(((byte)(18)))));
            this.button_ModificarSabor.Location = new System.Drawing.Point(175, 3);
            this.button_ModificarSabor.Name = "button_ModificarSabor";
            this.button_ModificarSabor.Size = new System.Drawing.Size(165, 47);
            this.button_ModificarSabor.TabIndex = 33;
            this.button_ModificarSabor.Text = "Modificar";
            this.button_ModificarSabor.UseVisualStyleBackColor = false;
            this.button_ModificarSabor.Click += new System.EventHandler(this.button_ModificarSabor_Click);
            // 
            // button_EliminarSabor
            // 
            this.button_EliminarSabor.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(191)))), ((int)(((byte)(18)))));
            this.button_EliminarSabor.Location = new System.Drawing.Point(519, 3);
            this.button_EliminarSabor.Name = "button_EliminarSabor";
            this.button_EliminarSabor.Size = new System.Drawing.Size(166, 47);
            this.button_EliminarSabor.TabIndex = 35;
            this.button_EliminarSabor.Text = "Eliminar";
            this.button_EliminarSabor.UseVisualStyleBackColor = false;
            this.button_EliminarSabor.Click += new System.EventHandler(this.button_EliminarSabor_Click);
            // 
            // button_CancelarSabor
            // 
            this.button_CancelarSabor.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(191)))), ((int)(((byte)(18)))));
            this.button_CancelarSabor.Location = new System.Drawing.Point(347, 3);
            this.button_CancelarSabor.Name = "button_CancelarSabor";
            this.button_CancelarSabor.Size = new System.Drawing.Size(165, 47);
            this.button_CancelarSabor.TabIndex = 36;
            this.button_CancelarSabor.Text = "Cancelar";
            this.button_CancelarSabor.UseVisualStyleBackColor = false;
            this.button_CancelarSabor.Click += new System.EventHandler(this.button_CancelarSabor_Click);
            // 
            // button_RegistrarSabor
            // 
            this.button_RegistrarSabor.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(191)))), ((int)(((byte)(18)))));
            this.button_RegistrarSabor.Location = new System.Drawing.Point(3, 3);
            this.button_RegistrarSabor.Name = "button_RegistrarSabor";
            this.button_RegistrarSabor.Size = new System.Drawing.Size(165, 47);
            this.button_RegistrarSabor.TabIndex = 34;
            this.button_RegistrarSabor.Text = "Registrar";
            this.button_RegistrarSabor.UseVisualStyleBackColor = false;
            this.button_RegistrarSabor.Click += new System.EventHandler(this.button_RegistrarSabor_Click);
            // 
            // groupBox2
            // 
            this.groupBox2.Controls.Add(this.tableLayoutPanel4);
            this.groupBox2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.groupBox2.Location = new System.Drawing.Point(3, 3);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new System.Drawing.Size(689, 430);
            this.groupBox2.TabIndex = 0;
            this.groupBox2.TabStop = false;
            this.groupBox2.Text = "Datos del sabor: ";
            // 
            // tableLayoutPanel4
            // 
            this.tableLayoutPanel4.ColumnCount = 2;
            this.tableLayoutPanel4.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 45.36082F));
            this.tableLayoutPanel4.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 54.63918F));
            this.tableLayoutPanel4.Controls.Add(this.txtbox_NombreSabor, 1, 0);
            this.tableLayoutPanel4.Controls.Add(this.label12, 0, 0);
            this.tableLayoutPanel4.Controls.Add(this.cantidad_sabor_Estetico, 0, 1);
            this.tableLayoutPanel4.Controls.Add(this.txtboxCantidadStockSabor, 1, 1);
            this.tableLayoutPanel4.Controls.Add(this.label1, 0, 4);
            this.tableLayoutPanel4.Controls.Add(this.txtbox_IngresarPrecioUnitarioEmpanadas, 1, 4);
            this.tableLayoutPanel4.Controls.Add(this.label2, 0, 2);
            this.tableLayoutPanel4.Controls.Add(this.radioButton_Si_PrecioUnitario, 0, 3);
            this.tableLayoutPanel4.Controls.Add(this.radioButton_No_PrecioUnitario, 1, 3);
            this.tableLayoutPanel4.Controls.Add(this.txtbox_costoUnitario_de_Elaboracion, 1, 5);
            this.tableLayoutPanel4.Controls.Add(this.label11, 0, 5);
            this.tableLayoutPanel4.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutPanel4.Location = new System.Drawing.Point(3, 22);
            this.tableLayoutPanel4.Name = "tableLayoutPanel4";
            this.tableLayoutPanel4.RowCount = 6;
            this.tableLayoutPanel4.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 18.9911F));
            this.tableLayoutPanel4.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 24.0356F));
            this.tableLayoutPanel4.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 18.9911F));
            this.tableLayoutPanel4.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 18.9911F));
            this.tableLayoutPanel4.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 18.9911F));
            this.tableLayoutPanel4.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 53F));
            this.tableLayoutPanel4.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 20F));
            this.tableLayoutPanel4.Size = new System.Drawing.Size(683, 405);
            this.tableLayoutPanel4.TabIndex = 38;
            // 
            // txtbox_NombreSabor
            // 
            this.txtbox_NombreSabor.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.txtbox_NombreSabor.Location = new System.Drawing.Point(312, 20);
            this.txtbox_NombreSabor.Name = "txtbox_NombreSabor";
            this.txtbox_NombreSabor.Size = new System.Drawing.Size(368, 26);
            this.txtbox_NombreSabor.TabIndex = 27;
            this.txtbox_NombreSabor.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtbox_NombreSabor_KeyPress_1);
            // 
            // label12
            // 
            this.label12.Dock = System.Windows.Forms.DockStyle.Fill;
            this.label12.Location = new System.Drawing.Point(3, 0);
            this.label12.Name = "label12";
            this.label12.Size = new System.Drawing.Size(303, 66);
            this.label12.TabIndex = 28;
            this.label12.Text = "Nombre del sabor:";
            this.label12.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // cantidad_sabor_Estetico
            // 
            this.cantidad_sabor_Estetico.Dock = System.Windows.Forms.DockStyle.Fill;
            this.cantidad_sabor_Estetico.Location = new System.Drawing.Point(3, 66);
            this.cantidad_sabor_Estetico.Name = "cantidad_sabor_Estetico";
            this.cantidad_sabor_Estetico.Size = new System.Drawing.Size(303, 84);
            this.cantidad_sabor_Estetico.TabIndex = 32;
            this.cantidad_sabor_Estetico.Text = "Cantidad de stock del sabor:";
            this.cantidad_sabor_Estetico.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // txtboxCantidadStockSabor
            // 
            this.txtboxCantidadStockSabor.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.txtboxCantidadStockSabor.Location = new System.Drawing.Point(312, 95);
            this.txtboxCantidadStockSabor.Name = "txtboxCantidadStockSabor";
            this.txtboxCantidadStockSabor.Size = new System.Drawing.Size(368, 26);
            this.txtboxCantidadStockSabor.TabIndex = 31;
            this.txtboxCantidadStockSabor.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtboxCantidadStockSabor_KeyPress);
            // 
            // label1
            // 
            this.label1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.label1.Location = new System.Drawing.Point(3, 282);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(303, 66);
            this.label1.TabIndex = 34;
            this.label1.Text = "Ingrese Precio Unitario (Empanadas):";
            this.label1.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // txtbox_IngresarPrecioUnitarioEmpanadas
            // 
            this.txtbox_IngresarPrecioUnitarioEmpanadas.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.txtbox_IngresarPrecioUnitarioEmpanadas.Location = new System.Drawing.Point(312, 302);
            this.txtbox_IngresarPrecioUnitarioEmpanadas.Name = "txtbox_IngresarPrecioUnitarioEmpanadas";
            this.txtbox_IngresarPrecioUnitarioEmpanadas.Size = new System.Drawing.Size(368, 26);
            this.txtbox_IngresarPrecioUnitarioEmpanadas.TabIndex = 33;
            this.txtbox_IngresarPrecioUnitarioEmpanadas.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtbox_IngresarPrecioUnitarioEmpanadas_KeyPress);
            // 
            // label2
            // 
            this.tableLayoutPanel4.SetColumnSpan(this.label2, 2);
            this.label2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F);
            this.label2.Location = new System.Drawing.Point(3, 150);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(677, 66);
            this.label2.TabIndex = 37;
            this.label2.Text = "¿Desea actualizar los datos financieros? ";
            this.label2.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // radioButton_Si_PrecioUnitario
            // 
            this.radioButton_Si_PrecioUnitario.Location = new System.Drawing.Point(3, 219);
            this.radioButton_Si_PrecioUnitario.Name = "radioButton_Si_PrecioUnitario";
            this.radioButton_Si_PrecioUnitario.Size = new System.Drawing.Size(48, 24);
            this.radioButton_Si_PrecioUnitario.TabIndex = 35;
            this.radioButton_Si_PrecioUnitario.TabStop = true;
            this.radioButton_Si_PrecioUnitario.Text = "Si";
            this.radioButton_Si_PrecioUnitario.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.radioButton_Si_PrecioUnitario.UseVisualStyleBackColor = true;
            this.radioButton_Si_PrecioUnitario.CheckedChanged += new System.EventHandler(this.radioButton_Si_PrecioUnitario_CheckedChanged);
            // 
            // radioButton_No_PrecioUnitario
            // 
            this.radioButton_No_PrecioUnitario.Location = new System.Drawing.Point(312, 219);
            this.radioButton_No_PrecioUnitario.Name = "radioButton_No_PrecioUnitario";
            this.radioButton_No_PrecioUnitario.Size = new System.Drawing.Size(54, 24);
            this.radioButton_No_PrecioUnitario.TabIndex = 36;
            this.radioButton_No_PrecioUnitario.TabStop = true;
            this.radioButton_No_PrecioUnitario.Text = "No";
            this.radioButton_No_PrecioUnitario.UseVisualStyleBackColor = true;
            this.radioButton_No_PrecioUnitario.CheckedChanged += new System.EventHandler(this.radioButton_Si_PrecioUnitario_CheckedChanged);
            // 
            // txtbox_costoUnitario_de_Elaboracion
            // 
            this.txtbox_costoUnitario_de_Elaboracion.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.txtbox_costoUnitario_de_Elaboracion.Location = new System.Drawing.Point(312, 363);
            this.txtbox_costoUnitario_de_Elaboracion.Name = "txtbox_costoUnitario_de_Elaboracion";
            this.txtbox_costoUnitario_de_Elaboracion.Size = new System.Drawing.Size(368, 26);
            this.txtbox_costoUnitario_de_Elaboracion.TabIndex = 29;
            this.txtbox_costoUnitario_de_Elaboracion.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtbox_costoUnitario_de_Elaboracion_KeyPress);
            // 
            // label11
            // 
            this.label11.Dock = System.Windows.Forms.DockStyle.Fill;
            this.label11.Location = new System.Drawing.Point(3, 348);
            this.label11.Name = "label11";
            this.label11.Size = new System.Drawing.Size(303, 57);
            this.label11.TabIndex = 38;
            this.label11.Text = "Costo unitario de elaboración:";
            this.label11.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // FormCatalogo
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.Control;
            this.ClientSize = new System.Drawing.Size(1273, 742);
            this.Controls.Add(this.tableLayoutPanel1);
            this.Name = "FormCatalogo";
            this.Text = "FormCatalogo";
            this.tableLayoutPanel1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.tableLayoutPanel2.ResumeLayout(false);
            this.tableLayoutPanel3.ResumeLayout(false);
            this.groupBox2.ResumeLayout(false);
            this.tableLayoutPanel4.ResumeLayout(false);
            this.tableLayoutPanel4.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel1;
        private System.Windows.Forms.DataGridView dataGridView1;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.TextBox txtbox_BuscarSabor;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel2;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel3;
        private System.Windows.Forms.Button button_ModificarSabor;
        private System.Windows.Forms.Button button_EliminarSabor;
        private System.Windows.Forms.Button button_CancelarSabor;
        private System.Windows.Forms.Button button_RegistrarSabor;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel4;
        private System.Windows.Forms.TextBox txtbox_NombreSabor;
        private System.Windows.Forms.Label label12;
        private System.Windows.Forms.Label cantidad_sabor_Estetico;
        private System.Windows.Forms.TextBox txtboxCantidadStockSabor;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox txtbox_IngresarPrecioUnitarioEmpanadas;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.RadioButton radioButton_Si_PrecioUnitario;
        private System.Windows.Forms.RadioButton radioButton_No_PrecioUnitario;
        private System.Windows.Forms.TextBox txtbox_costoUnitario_de_Elaboracion;
        private System.Windows.Forms.Label label11;
    }
}