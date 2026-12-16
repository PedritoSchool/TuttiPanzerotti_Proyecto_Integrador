namespace TuttiPanzerotti_Proyecto_Integrador
{
    partial class FormVentas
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
            this.tabPage2 = new System.Windows.Forms.TabPage();
            this.button_ModificarVenta = new System.Windows.Forms.Button();
            this.button6 = new System.Windows.Forms.Button();
            this.label3 = new System.Windows.Forms.Label();
            this.button3 = new System.Windows.Forms.Button();
            this.panel3 = new System.Windows.Forms.Panel();
            this.groupBox3 = new System.Windows.Forms.GroupBox();
            this.dataGridView2 = new System.Windows.Forms.DataGridView();
            this.tabPage1 = new System.Windows.Forms.TabPage();
            this.panel2 = new System.Windows.Forms.Panel();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.groupBox5 = new System.Windows.Forms.GroupBox();
            this.txtbox_PagoCombinado_Efectivo = new System.Windows.Forms.TextBox();
            this.label9 = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.txtbox_PagoCombinado_Transferencia = new System.Windows.Forms.TextBox();
            this.lbl_EstadoCombinado = new System.Windows.Forms.Label();
            this.label8 = new System.Windows.Forms.Label();
            this.radioButton_No_Metodo_Pago = new System.Windows.Forms.RadioButton();
            this.radioButton_Si_Metodo_Pago = new System.Windows.Forms.RadioButton();
            this.comboBox_Metodo_Pago = new System.Windows.Forms.ComboBox();
            this.button4 = new System.Windows.Forms.Button();
            this.label2 = new System.Windows.Forms.Label();
            this.button1 = new System.Windows.Forms.Button();
            this.txtbox_Total_Calculado = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.panel1 = new System.Windows.Forms.Panel();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.tabControl1 = new System.Windows.Forms.TabControl();
            this.tabPage2.SuspendLayout();
            this.panel3.SuspendLayout();
            this.groupBox3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView2)).BeginInit();
            this.tabPage1.SuspendLayout();
            this.panel2.SuspendLayout();
            this.groupBox2.SuspendLayout();
            this.groupBox5.SuspendLayout();
            this.panel1.SuspendLayout();
            this.groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            this.tabControl1.SuspendLayout();
            this.SuspendLayout();
            // 
            // tabPage2
            // 
            this.tabPage2.Controls.Add(this.button_ModificarVenta);
            this.tabPage2.Controls.Add(this.button6);
            this.tabPage2.Controls.Add(this.label3);
            this.tabPage2.Controls.Add(this.button3);
            this.tabPage2.Controls.Add(this.panel3);
            this.tabPage2.Location = new System.Drawing.Point(4, 29);
            this.tabPage2.Name = "tabPage2";
            this.tabPage2.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage2.Size = new System.Drawing.Size(1212, 764);
            this.tabPage2.TabIndex = 1;
            this.tabPage2.Text = "Gestionar Ventas ";
            this.tabPage2.UseVisualStyleBackColor = true;
            // 
            // button_ModificarVenta
            // 
            this.button_ModificarVenta.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(191)))), ((int)(((byte)(18)))));
            this.button_ModificarVenta.Location = new System.Drawing.Point(335, 587);
            this.button_ModificarVenta.Name = "button_ModificarVenta";
            this.button_ModificarVenta.Size = new System.Drawing.Size(141, 51);
            this.button_ModificarVenta.TabIndex = 12;
            this.button_ModificarVenta.Text = "Modificar Venta";
            this.button_ModificarVenta.UseVisualStyleBackColor = false;
            this.button_ModificarVenta.Click += new System.EventHandler(this.button_ModificarVenta_Click);
            // 
            // button6
            // 
            this.button6.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(191)))), ((int)(((byte)(18)))));
            this.button6.Location = new System.Drawing.Point(629, 587);
            this.button6.Name = "button6";
            this.button6.Size = new System.Drawing.Size(216, 51);
            this.button6.TabIndex = 11;
            this.button6.Text = "Marcar como Entregado";
            this.button6.UseVisualStyleBackColor = false;
            this.button6.Click += new System.EventHandler(this.button6_Click);
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(430, 672);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(362, 20);
            this.label3.TabIndex = 10;
            this.label3.Text = "Ver si se puede eliminar con el DATAGRIDVIEW. ";
            this.label3.Visible = false;
            // 
            // button3
            // 
            this.button3.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(191)))), ((int)(((byte)(18)))));
            this.button3.Location = new System.Drawing.Point(482, 587);
            this.button3.Name = "button3";
            this.button3.Size = new System.Drawing.Size(141, 51);
            this.button3.TabIndex = 3;
            this.button3.Text = "Eliminar Venta";
            this.button3.UseVisualStyleBackColor = false;
            this.button3.Click += new System.EventHandler(this.button3_Click);
            // 
            // panel3
            // 
            this.panel3.Controls.Add(this.groupBox3);
            this.panel3.Location = new System.Drawing.Point(6, 16);
            this.panel3.Name = "panel3";
            this.panel3.Size = new System.Drawing.Size(1187, 550);
            this.panel3.TabIndex = 3;
            // 
            // groupBox3
            // 
            this.groupBox3.Controls.Add(this.dataGridView2);
            this.groupBox3.Dock = System.Windows.Forms.DockStyle.Fill;
            this.groupBox3.Location = new System.Drawing.Point(0, 0);
            this.groupBox3.Name = "groupBox3";
            this.groupBox3.Size = new System.Drawing.Size(1187, 550);
            this.groupBox3.TabIndex = 0;
            this.groupBox3.TabStop = false;
            this.groupBox3.Text = "Ventas Realizadas";
            // 
            // dataGridView2
            // 
            this.dataGridView2.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dataGridView2.Location = new System.Drawing.Point(3, 22);
            this.dataGridView2.Name = "dataGridView2";
            this.dataGridView2.ReadOnly = true;
            this.dataGridView2.RowHeadersWidth = 62;
            this.dataGridView2.RowTemplate.Height = 28;
            this.dataGridView2.Size = new System.Drawing.Size(1181, 525);
            this.dataGridView2.TabIndex = 0;
            // 
            // tabPage1
            // 
            this.tabPage1.Controls.Add(this.panel2);
            this.tabPage1.Controls.Add(this.panel1);
            this.tabPage1.Location = new System.Drawing.Point(4, 29);
            this.tabPage1.Name = "tabPage1";
            this.tabPage1.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage1.Size = new System.Drawing.Size(1212, 764);
            this.tabPage1.TabIndex = 0;
            this.tabPage1.Text = "Cobrar Pedidos";
            this.tabPage1.UseVisualStyleBackColor = true;
            // 
            // panel2
            // 
            this.panel2.Controls.Add(this.groupBox2);
            this.panel2.Location = new System.Drawing.Point(6, 432);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(896, 354);
            this.panel2.TabIndex = 3;
            // 
            // groupBox2
            // 
            this.groupBox2.Controls.Add(this.groupBox5);
            this.groupBox2.Controls.Add(this.label8);
            this.groupBox2.Controls.Add(this.radioButton_No_Metodo_Pago);
            this.groupBox2.Controls.Add(this.radioButton_Si_Metodo_Pago);
            this.groupBox2.Controls.Add(this.comboBox_Metodo_Pago);
            this.groupBox2.Controls.Add(this.button4);
            this.groupBox2.Controls.Add(this.label2);
            this.groupBox2.Controls.Add(this.button1);
            this.groupBox2.Controls.Add(this.txtbox_Total_Calculado);
            this.groupBox2.Controls.Add(this.label1);
            this.groupBox2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.groupBox2.Location = new System.Drawing.Point(0, 0);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new System.Drawing.Size(896, 354);
            this.groupBox2.TabIndex = 1;
            this.groupBox2.TabStop = false;
            this.groupBox2.Text = "Calculo de Pedido ";
            // 
            // groupBox5
            // 
            this.groupBox5.Controls.Add(this.txtbox_PagoCombinado_Efectivo);
            this.groupBox5.Controls.Add(this.label9);
            this.groupBox5.Controls.Add(this.label7);
            this.groupBox5.Controls.Add(this.txtbox_PagoCombinado_Transferencia);
            this.groupBox5.Controls.Add(this.lbl_EstadoCombinado);
            this.groupBox5.Location = new System.Drawing.Point(404, 25);
            this.groupBox5.Name = "groupBox5";
            this.groupBox5.Size = new System.Drawing.Size(422, 207);
            this.groupBox5.TabIndex = 14;
            this.groupBox5.TabStop = false;
            this.groupBox5.Text = "Pago combinado";
            // 
            // txtbox_PagoCombinado_Efectivo
            // 
            this.txtbox_PagoCombinado_Efectivo.Location = new System.Drawing.Point(241, 99);
            this.txtbox_PagoCombinado_Efectivo.Name = "txtbox_PagoCombinado_Efectivo";
            this.txtbox_PagoCombinado_Efectivo.Size = new System.Drawing.Size(148, 26);
            this.txtbox_PagoCombinado_Efectivo.TabIndex = 11;
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Location = new System.Drawing.Point(34, 99);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(196, 20);
            this.label9.TabIndex = 10;
            this.label9.Text = "Ingresar monto (Efectivo): ";
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Location = new System.Drawing.Point(6, 29);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(236, 20);
            this.label7.TabIndex = 8;
            this.label7.Text = "Ingresar monto (Transferencia): ";
            // 
            // txtbox_PagoCombinado_Transferencia
            // 
            this.txtbox_PagoCombinado_Transferencia.Location = new System.Drawing.Point(241, 29);
            this.txtbox_PagoCombinado_Transferencia.Name = "txtbox_PagoCombinado_Transferencia";
            this.txtbox_PagoCombinado_Transferencia.Size = new System.Drawing.Size(148, 26);
            this.txtbox_PagoCombinado_Transferencia.TabIndex = 9;
            // 
            // lbl_EstadoCombinado
            // 
            this.lbl_EstadoCombinado.AutoSize = true;
            this.lbl_EstadoCombinado.Location = new System.Drawing.Point(17, 131);
            this.lbl_EstadoCombinado.Name = "lbl_EstadoCombinado";
            this.lbl_EstadoCombinado.Size = new System.Drawing.Size(71, 20);
            this.lbl_EstadoCombinado.TabIndex = 7;
            this.lbl_EstadoCombinado.Text = "Faltan $ ";
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Location = new System.Drawing.Point(11, 142);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(327, 20);
            this.label8.TabIndex = 13;
            this.label8.Text = "¿El pago es en diferentes metodos de pago?";
            // 
            // radioButton_No_Metodo_Pago
            // 
            this.radioButton_No_Metodo_Pago.AutoSize = true;
            this.radioButton_No_Metodo_Pago.Location = new System.Drawing.Point(106, 182);
            this.radioButton_No_Metodo_Pago.Name = "radioButton_No_Metodo_Pago";
            this.radioButton_No_Metodo_Pago.Size = new System.Drawing.Size(54, 24);
            this.radioButton_No_Metodo_Pago.TabIndex = 12;
            this.radioButton_No_Metodo_Pago.TabStop = true;
            this.radioButton_No_Metodo_Pago.Text = "No";
            this.radioButton_No_Metodo_Pago.UseVisualStyleBackColor = true;
            this.radioButton_No_Metodo_Pago.CheckedChanged += new System.EventHandler(this.radioButton_No_Metodo_Pago_CheckedChanged);
            // 
            // radioButton_Si_Metodo_Pago
            // 
            this.radioButton_Si_Metodo_Pago.AutoSize = true;
            this.radioButton_Si_Metodo_Pago.Location = new System.Drawing.Point(22, 181);
            this.radioButton_Si_Metodo_Pago.Name = "radioButton_Si_Metodo_Pago";
            this.radioButton_Si_Metodo_Pago.Size = new System.Drawing.Size(48, 24);
            this.radioButton_Si_Metodo_Pago.TabIndex = 11;
            this.radioButton_Si_Metodo_Pago.TabStop = true;
            this.radioButton_Si_Metodo_Pago.Text = "Si";
            this.radioButton_Si_Metodo_Pago.UseVisualStyleBackColor = true;
            this.radioButton_Si_Metodo_Pago.CheckedChanged += new System.EventHandler(this.radioButton_Si_Metodo_Pago_CheckedChanged);
            // 
            // comboBox_Metodo_Pago
            // 
            this.comboBox_Metodo_Pago.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboBox_Metodo_Pago.FormattingEnabled = true;
            this.comboBox_Metodo_Pago.Items.AddRange(new object[] {
            "Transferencia",
            "Efectivo"});
            this.comboBox_Metodo_Pago.Location = new System.Drawing.Point(22, 111);
            this.comboBox_Metodo_Pago.Name = "comboBox_Metodo_Pago";
            this.comboBox_Metodo_Pago.Size = new System.Drawing.Size(121, 28);
            this.comboBox_Metodo_Pago.TabIndex = 10;
            // 
            // button4
            // 
            this.button4.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(191)))), ((int)(((byte)(18)))));
            this.button4.Location = new System.Drawing.Point(8, 228);
            this.button4.Name = "button4";
            this.button4.Size = new System.Drawing.Size(134, 35);
            this.button4.TabIndex = 6;
            this.button4.Text = "Cancelar";
            this.button4.UseVisualStyleBackColor = false;
            this.button4.Click += new System.EventHandler(this.button4_Click);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(17, 88);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(126, 20);
            this.label2.TabIndex = 5;
            this.label2.Text = "Método de Pago";
            // 
            // button1
            // 
            this.button1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(191)))), ((int)(((byte)(18)))));
            this.button1.Location = new System.Drawing.Point(148, 227);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(134, 35);
            this.button1.TabIndex = 4;
            this.button1.Text = "Confirmar Cobro";
            this.button1.UseVisualStyleBackColor = false;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // txtbox_Total_Calculado
            // 
            this.txtbox_Total_Calculado.Enabled = false;
            this.txtbox_Total_Calculado.Location = new System.Drawing.Point(134, 44);
            this.txtbox_Total_Calculado.Name = "txtbox_Total_Calculado";
            this.txtbox_Total_Calculado.Size = new System.Drawing.Size(112, 26);
            this.txtbox_Total_Calculado.TabIndex = 1;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(11, 44);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(123, 20);
            this.label1.TabIndex = 0;
            this.label1.Text = "Total calculado: ";
            // 
            // panel1
            // 
            this.panel1.Controls.Add(this.groupBox1);
            this.panel1.Location = new System.Drawing.Point(6, 6);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(1187, 420);
            this.panel1.TabIndex = 2;
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.dataGridView1);
            this.groupBox1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.groupBox1.Location = new System.Drawing.Point(0, 0);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(1187, 420);
            this.groupBox1.TabIndex = 0;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Pedidos Pendiente / En Reparto";
            // 
            // dataGridView1
            // 
            this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView1.Location = new System.Drawing.Point(3, 22);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.ReadOnly = true;
            this.dataGridView1.RowHeadersWidth = 62;
            this.dataGridView1.RowTemplate.Height = 28;
            this.dataGridView1.Size = new System.Drawing.Size(1178, 398);
            this.dataGridView1.TabIndex = 0;
            this.dataGridView1.SelectionChanged += new System.EventHandler(this.dataGridView1_SelectionChanged);
            // 
            // tabControl1
            // 
            this.tabControl1.Controls.Add(this.tabPage1);
            this.tabControl1.Controls.Add(this.tabPage2);
            this.tabControl1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tabControl1.Location = new System.Drawing.Point(0, 0);
            this.tabControl1.Name = "tabControl1";
            this.tabControl1.SelectedIndex = 0;
            this.tabControl1.Size = new System.Drawing.Size(1220, 797);
            this.tabControl1.TabIndex = 2;
            // 
            // FormVentas
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.Control;
            this.ClientSize = new System.Drawing.Size(1220, 797);
            this.Controls.Add(this.tabControl1);
            this.Name = "FormVentas";
            this.Text = "FormVentas";
            this.Load += new System.EventHandler(this.FormVentas_Load);
            this.tabPage2.ResumeLayout(false);
            this.tabPage2.PerformLayout();
            this.panel3.ResumeLayout(false);
            this.groupBox3.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView2)).EndInit();
            this.tabPage1.ResumeLayout(false);
            this.panel2.ResumeLayout(false);
            this.groupBox2.ResumeLayout(false);
            this.groupBox2.PerformLayout();
            this.groupBox5.ResumeLayout(false);
            this.groupBox5.PerformLayout();
            this.panel1.ResumeLayout(false);
            this.groupBox1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            this.tabControl1.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.TabPage tabPage2;
        private System.Windows.Forms.Panel panel3;
        private System.Windows.Forms.GroupBox groupBox3;
        private System.Windows.Forms.DataGridView dataGridView2;
        private System.Windows.Forms.TabPage tabPage1;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.DataGridView dataGridView1;
        private System.Windows.Forms.TabControl tabControl1;
        private System.Windows.Forms.Button button3;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.Button button4;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.TextBox txtbox_Total_Calculado;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox txtbox_PagoCombinado_Transferencia;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label lbl_EstadoCombinado;
        private System.Windows.Forms.ComboBox comboBox_Metodo_Pago;
        private System.Windows.Forms.GroupBox groupBox5;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.RadioButton radioButton_No_Metodo_Pago;
        private System.Windows.Forms.RadioButton radioButton_Si_Metodo_Pago;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.TextBox txtbox_PagoCombinado_Efectivo;
        private System.Windows.Forms.Button button6;
        private System.Windows.Forms.Button button_ModificarVenta;
    }
}