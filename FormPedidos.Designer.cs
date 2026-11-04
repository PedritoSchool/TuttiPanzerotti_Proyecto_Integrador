namespace TuttiPanzerotti_Proyecto_Integrador
{
    partial class FormPedidos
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
            this.button_GuardarPedido = new System.Windows.Forms.Button();
            this.groupBox6 = new System.Windows.Forms.GroupBox();
            this.tabControl1 = new System.Windows.Forms.TabControl();
            this.tabPage1 = new System.Windows.Forms.TabPage();
            this.tableLayoutPanel1 = new System.Windows.Forms.TableLayoutPanel();
            this.groupBox4 = new System.Windows.Forms.GroupBox();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.lbl_EstadoActualCantidadEmpanada = new System.Windows.Forms.Label();
            this.button_AgregarCyS_A_Lista = new System.Windows.Forms.Button();
            this.numericUpDown_CantidadSabores = new System.Windows.Forms.NumericUpDown();
            this.comboBox_Sabores = new System.Windows.Forms.ComboBox();
            this.label4 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.groupBox5 = new System.Windows.Forms.GroupBox();
            this.button_MediaDocena = new System.Windows.Forms.Button();
            this.button_1DocenaRapido = new System.Windows.Forms.Button();
            this.numericUpDown_CantidadTotal = new System.Windows.Forms.NumericUpDown();
            this.label3 = new System.Windows.Forms.Label();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.button_BorrarFila = new System.Windows.Forms.Button();
            this.dataGridView_Carrito = new System.Windows.Forms.DataGridView();
            this.idSabor = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Nombre = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Cantidad = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.PrecioUnit = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Subtotal = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.button1 = new System.Windows.Forms.Button();
            this.groupBox3 = new System.Windows.Forms.GroupBox();
            this.txtbox_Direccion = new System.Windows.Forms.TextBox();
            this.txtbox_Apellido = new System.Windows.Forms.TextBox();
            this.txtbox_Nombre = new System.Windows.Forms.TextBox();
            this.txtbox_NumeroTClienteRegistrarPedidos = new System.Windows.Forms.TextBox();
            this.tabPage2 = new System.Windows.Forms.TabPage();
            this.panel2 = new System.Windows.Forms.Panel();
            this.button_BuscarGestionP = new System.Windows.Forms.Button();
            this.txtbox_FiltrarTelefonoPedidos = new System.Windows.Forms.TextBox();
            this.panel1 = new System.Windows.Forms.Panel();
            this.groupBox8 = new System.Windows.Forms.GroupBox();
            this.dataGridView_Pedidos = new System.Windows.Forms.DataGridView();
            this.groupBox7 = new System.Windows.Forms.GroupBox();
            this.button_ModificarPedido = new System.Windows.Forms.Button();
            this.button_CancelarPedido = new System.Windows.Forms.Button();
            this.button_Limpiar = new System.Windows.Forms.Button();
            this.tabControl1.SuspendLayout();
            this.tabPage1.SuspendLayout();
            this.tableLayoutPanel1.SuspendLayout();
            this.groupBox4.SuspendLayout();
            this.groupBox2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDown_CantidadSabores)).BeginInit();
            this.groupBox5.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDown_CantidadTotal)).BeginInit();
            this.groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView_Carrito)).BeginInit();
            this.groupBox3.SuspendLayout();
            this.tabPage2.SuspendLayout();
            this.panel2.SuspendLayout();
            this.panel1.SuspendLayout();
            this.groupBox8.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView_Pedidos)).BeginInit();
            this.groupBox7.SuspendLayout();
            this.SuspendLayout();
            // 
            // button_GuardarPedido
            // 
            this.button_GuardarPedido.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F);
            this.button_GuardarPedido.Location = new System.Drawing.Point(477, 477);
            this.button_GuardarPedido.Name = "button_GuardarPedido";
            this.button_GuardarPedido.Size = new System.Drawing.Size(268, 48);
            this.button_GuardarPedido.TabIndex = 6;
            this.button_GuardarPedido.Text = "Guardar Pedido";
            this.button_GuardarPedido.UseVisualStyleBackColor = true;
            this.button_GuardarPedido.Click += new System.EventHandler(this.button_GuardarPedido_Click);
            // 
            // groupBox6
            // 
            this.groupBox6.Location = new System.Drawing.Point(69, 22);
            this.groupBox6.Name = "groupBox6";
            this.groupBox6.Size = new System.Drawing.Size(200, 100);
            this.groupBox6.TabIndex = 10;
            this.groupBox6.TabStop = false;
            this.groupBox6.Text = "groupBox6";
            // 
            // tabControl1
            // 
            this.tabControl1.Controls.Add(this.tabPage1);
            this.tabControl1.Controls.Add(this.tabPage2);
            this.tabControl1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tabControl1.Location = new System.Drawing.Point(0, 0);
            this.tabControl1.Name = "tabControl1";
            this.tabControl1.SelectedIndex = 0;
            this.tabControl1.Size = new System.Drawing.Size(1125, 718);
            this.tabControl1.TabIndex = 7;
            // 
            // tabPage1
            // 
            this.tabPage1.Controls.Add(this.tableLayoutPanel1);
            this.tabPage1.Location = new System.Drawing.Point(4, 29);
            this.tabPage1.Name = "tabPage1";
            this.tabPage1.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage1.Size = new System.Drawing.Size(1117, 685);
            this.tabPage1.TabIndex = 0;
            this.tabPage1.Text = "Registrar Pedidos";
            this.tabPage1.UseVisualStyleBackColor = true;
            // 
            // tableLayoutPanel1
            // 
            this.tableLayoutPanel1.ColumnCount = 1;
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel1.Controls.Add(this.groupBox4, 0, 1);
            this.tableLayoutPanel1.Controls.Add(this.groupBox3, 0, 0);
            this.tableLayoutPanel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutPanel1.Location = new System.Drawing.Point(3, 3);
            this.tableLayoutPanel1.Name = "tableLayoutPanel1";
            this.tableLayoutPanel1.RowCount = 2;
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel1.Size = new System.Drawing.Size(1111, 679);
            this.tableLayoutPanel1.TabIndex = 5;
            // 
            // groupBox4
            // 
            this.groupBox4.Controls.Add(this.button_Limpiar);
            this.groupBox4.Controls.Add(this.groupBox2);
            this.groupBox4.Controls.Add(this.button_GuardarPedido);
            this.groupBox4.Controls.Add(this.groupBox5);
            this.groupBox4.Controls.Add(this.groupBox1);
            this.groupBox4.Dock = System.Windows.Forms.DockStyle.Fill;
            this.groupBox4.Location = new System.Drawing.Point(3, 94);
            this.groupBox4.Name = "groupBox4";
            this.groupBox4.Size = new System.Drawing.Size(1105, 582);
            this.groupBox4.TabIndex = 4;
            this.groupBox4.TabStop = false;
            this.groupBox4.Text = "Armado del pedido";
            // 
            // groupBox2
            // 
            this.groupBox2.Controls.Add(this.lbl_EstadoActualCantidadEmpanada);
            this.groupBox2.Controls.Add(this.button_AgregarCyS_A_Lista);
            this.groupBox2.Controls.Add(this.numericUpDown_CantidadSabores);
            this.groupBox2.Controls.Add(this.comboBox_Sabores);
            this.groupBox2.Controls.Add(this.label4);
            this.groupBox2.Controls.Add(this.label2);
            this.groupBox2.Location = new System.Drawing.Point(10, 159);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new System.Drawing.Size(325, 195);
            this.groupBox2.TabIndex = 3;
            this.groupBox2.TabStop = false;
            this.groupBox2.Text = "2. SELECCIÓN DE SABORES";
            // 
            // lbl_EstadoActualCantidadEmpanada
            // 
            this.lbl_EstadoActualCantidadEmpanada.AutoSize = true;
            this.lbl_EstadoActualCantidadEmpanada.Location = new System.Drawing.Point(6, 159);
            this.lbl_EstadoActualCantidadEmpanada.Name = "lbl_EstadoActualCantidadEmpanada";
            this.lbl_EstadoActualCantidadEmpanada.Size = new System.Drawing.Size(214, 20);
            this.lbl_EstadoActualCantidadEmpanada.TabIndex = 9;
            this.lbl_EstadoActualCantidadEmpanada.Text = "Estado: Faltan  - empanadas";
            // 
            // button_AgregarCyS_A_Lista
            // 
            this.button_AgregarCyS_A_Lista.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(191)))), ((int)(((byte)(18)))));
            this.button_AgregarCyS_A_Lista.Location = new System.Drawing.Point(54, 106);
            this.button_AgregarCyS_A_Lista.Name = "button_AgregarCyS_A_Lista";
            this.button_AgregarCyS_A_Lista.Size = new System.Drawing.Size(190, 36);
            this.button_AgregarCyS_A_Lista.TabIndex = 8;
            this.button_AgregarCyS_A_Lista.Text = "✅ Agregar a la lista";
            this.button_AgregarCyS_A_Lista.UseVisualStyleBackColor = false;
            this.button_AgregarCyS_A_Lista.Click += new System.EventHandler(this.button_AgregarCyS_A_Lista_Click);
            // 
            // numericUpDown_CantidadSabores
            // 
            this.numericUpDown_CantidadSabores.Location = new System.Drawing.Point(163, 56);
            this.numericUpDown_CantidadSabores.Name = "numericUpDown_CantidadSabores";
            this.numericUpDown_CantidadSabores.Size = new System.Drawing.Size(120, 26);
            this.numericUpDown_CantidadSabores.TabIndex = 7;
            // 
            // comboBox_Sabores
            // 
            this.comboBox_Sabores.FormattingEnabled = true;
            this.comboBox_Sabores.Location = new System.Drawing.Point(162, 22);
            this.comboBox_Sabores.Name = "comboBox_Sabores";
            this.comboBox_Sabores.Size = new System.Drawing.Size(121, 28);
            this.comboBox_Sabores.TabIndex = 2;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(79, 58);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(77, 20);
            this.label4.TabIndex = 6;
            this.label4.Text = "Cantidad:";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(8, 22);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(151, 20);
            this.label2.TabIndex = 3;
            this.label2.Text = "Seleccione el sabor:";
            // 
            // groupBox5
            // 
            this.groupBox5.Controls.Add(this.button_MediaDocena);
            this.groupBox5.Controls.Add(this.button_1DocenaRapido);
            this.groupBox5.Controls.Add(this.numericUpDown_CantidadTotal);
            this.groupBox5.Controls.Add(this.label3);
            this.groupBox5.Location = new System.Drawing.Point(6, 41);
            this.groupBox5.Name = "groupBox5";
            this.groupBox5.Size = new System.Drawing.Size(933, 100);
            this.groupBox5.TabIndex = 3;
            this.groupBox5.TabStop = false;
            this.groupBox5.Text = "1. TOPE TOTAL DEL PEDIDO";
            // 
            // button_MediaDocena
            // 
            this.button_MediaDocena.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(191)))), ((int)(((byte)(18)))));
            this.button_MediaDocena.Location = new System.Drawing.Point(406, 25);
            this.button_MediaDocena.Name = "button_MediaDocena";
            this.button_MediaDocena.Size = new System.Drawing.Size(110, 34);
            this.button_MediaDocena.TabIndex = 7;
            this.button_MediaDocena.Text = "1/2 Docena";
            this.button_MediaDocena.UseVisualStyleBackColor = false;
            this.button_MediaDocena.Click += new System.EventHandler(this.button_MediaDocena_Click);
            // 
            // button_1DocenaRapido
            // 
            this.button_1DocenaRapido.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(191)))), ((int)(((byte)(18)))));
            this.button_1DocenaRapido.Location = new System.Drawing.Point(287, 25);
            this.button_1DocenaRapido.Name = "button_1DocenaRapido";
            this.button_1DocenaRapido.Size = new System.Drawing.Size(113, 34);
            this.button_1DocenaRapido.TabIndex = 6;
            this.button_1DocenaRapido.Text = "1 Docena";
            this.button_1DocenaRapido.UseVisualStyleBackColor = false;
            this.button_1DocenaRapido.Click += new System.EventHandler(this.button_1DocenaRapido_Click);
            // 
            // numericUpDown_CantidadTotal
            // 
            this.numericUpDown_CantidadTotal.Location = new System.Drawing.Point(139, 33);
            this.numericUpDown_CantidadTotal.Name = "numericUpDown_CantidadTotal";
            this.numericUpDown_CantidadTotal.Size = new System.Drawing.Size(120, 26);
            this.numericUpDown_CantidadTotal.TabIndex = 5;
            this.numericUpDown_CantidadTotal.ValueChanged += new System.EventHandler(this.numericUpDown_CantidadTotal_ValueChanged);
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(27, 33);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(116, 20);
            this.label3.TabIndex = 4;
            this.label3.Text = "Cantidad total: ";
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.button_BorrarFila);
            this.groupBox1.Controls.Add(this.dataGridView_Carrito);
            this.groupBox1.Controls.Add(this.button1);
            this.groupBox1.Location = new System.Drawing.Point(352, 159);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(587, 259);
            this.groupBox1.TabIndex = 2;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "3. CARRITO";
            // 
            // button_BorrarFila
            // 
            this.button_BorrarFila.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(191)))), ((int)(((byte)(18)))));
            this.button_BorrarFila.Location = new System.Drawing.Point(459, 107);
            this.button_BorrarFila.Name = "button_BorrarFila";
            this.button_BorrarFila.Size = new System.Drawing.Size(110, 35);
            this.button_BorrarFila.TabIndex = 2;
            this.button_BorrarFila.Text = "Borrar fila";
            this.button_BorrarFila.UseVisualStyleBackColor = false;
            this.button_BorrarFila.Click += new System.EventHandler(this.button_BorrarFila_Click);
            // 
            // dataGridView_Carrito
            // 
            this.dataGridView_Carrito.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView_Carrito.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.idSabor,
            this.Nombre,
            this.Cantidad,
            this.PrecioUnit,
            this.Subtotal});
            this.dataGridView_Carrito.Location = new System.Drawing.Point(9, 25);
            this.dataGridView_Carrito.Name = "dataGridView_Carrito";
            this.dataGridView_Carrito.ReadOnly = true;
            this.dataGridView_Carrito.RowHeadersWidth = 62;
            this.dataGridView_Carrito.RowTemplate.Height = 28;
            this.dataGridView_Carrito.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dataGridView_Carrito.Size = new System.Drawing.Size(430, 225);
            this.dataGridView_Carrito.TabIndex = 1;
            // 
            // idSabor
            // 
            this.idSabor.HeaderText = "idSabor";
            this.idSabor.MinimumWidth = 8;
            this.idSabor.Name = "idSabor";
            this.idSabor.ReadOnly = true;
            this.idSabor.Visible = false;
            this.idSabor.Width = 150;
            // 
            // Nombre
            // 
            this.Nombre.HeaderText = "Nombre";
            this.Nombre.MinimumWidth = 8;
            this.Nombre.Name = "Nombre";
            this.Nombre.ReadOnly = true;
            this.Nombre.Width = 150;
            // 
            // Cantidad
            // 
            this.Cantidad.HeaderText = "Cantidad";
            this.Cantidad.MinimumWidth = 8;
            this.Cantidad.Name = "Cantidad";
            this.Cantidad.ReadOnly = true;
            this.Cantidad.Width = 150;
            // 
            // PrecioUnit
            // 
            this.PrecioUnit.HeaderText = "Precio Unit.";
            this.PrecioUnit.MinimumWidth = 8;
            this.PrecioUnit.Name = "PrecioUnit";
            this.PrecioUnit.ReadOnly = true;
            this.PrecioUnit.Width = 150;
            // 
            // Subtotal
            // 
            this.Subtotal.HeaderText = "Subtotal";
            this.Subtotal.MinimumWidth = 8;
            this.Subtotal.Name = "Subtotal";
            this.Subtotal.ReadOnly = true;
            this.Subtotal.Width = 150;
            // 
            // button1
            // 
            this.button1.Location = new System.Drawing.Point(108, 282);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(141, 34);
            this.button1.TabIndex = 0;
            this.button1.Text = "Registrar Pedido";
            this.button1.UseVisualStyleBackColor = true;
            // 
            // groupBox3
            // 
            this.groupBox3.AutoSize = true;
            this.groupBox3.Controls.Add(this.txtbox_Direccion);
            this.groupBox3.Controls.Add(this.txtbox_Apellido);
            this.groupBox3.Controls.Add(this.txtbox_Nombre);
            this.groupBox3.Controls.Add(this.txtbox_NumeroTClienteRegistrarPedidos);
            this.groupBox3.Dock = System.Windows.Forms.DockStyle.Fill;
            this.groupBox3.Location = new System.Drawing.Point(3, 3);
            this.groupBox3.Name = "groupBox3";
            this.groupBox3.Size = new System.Drawing.Size(1105, 85);
            this.groupBox3.TabIndex = 3;
            this.groupBox3.TabStop = false;
            this.groupBox3.Text = "Datos del Cliente";
            // 
            // txtbox_Direccion
            // 
            this.txtbox_Direccion.Location = new System.Drawing.Point(652, 34);
            this.txtbox_Direccion.Name = "txtbox_Direccion";
            this.txtbox_Direccion.Size = new System.Drawing.Size(216, 26);
            this.txtbox_Direccion.TabIndex = 8;
            // 
            // txtbox_Apellido
            // 
            this.txtbox_Apellido.Location = new System.Drawing.Point(460, 34);
            this.txtbox_Apellido.Name = "txtbox_Apellido";
            this.txtbox_Apellido.Size = new System.Drawing.Size(177, 26);
            this.txtbox_Apellido.TabIndex = 6;
            // 
            // txtbox_Nombre
            // 
            this.txtbox_Nombre.Location = new System.Drawing.Point(257, 34);
            this.txtbox_Nombre.Name = "txtbox_Nombre";
            this.txtbox_Nombre.Size = new System.Drawing.Size(181, 26);
            this.txtbox_Nombre.TabIndex = 4;
            // 
            // txtbox_NumeroTClienteRegistrarPedidos
            // 
            this.txtbox_NumeroTClienteRegistrarPedidos.Location = new System.Drawing.Point(22, 34);
            this.txtbox_NumeroTClienteRegistrarPedidos.Name = "txtbox_NumeroTClienteRegistrarPedidos";
            this.txtbox_NumeroTClienteRegistrarPedidos.Size = new System.Drawing.Size(198, 26);
            this.txtbox_NumeroTClienteRegistrarPedidos.TabIndex = 2;
            this.txtbox_NumeroTClienteRegistrarPedidos.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtbox_NumeroTClienteRegistrarPedidos_KeyPress);
            this.txtbox_NumeroTClienteRegistrarPedidos.Leave += new System.EventHandler(this.txtbox_NumeroTClienteRegistrarPedidos_Leave);
            // 
            // tabPage2
            // 
            this.tabPage2.Controls.Add(this.panel2);
            this.tabPage2.Controls.Add(this.panel1);
            this.tabPage2.Controls.Add(this.groupBox7);
            this.tabPage2.Location = new System.Drawing.Point(4, 29);
            this.tabPage2.Name = "tabPage2";
            this.tabPage2.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage2.Size = new System.Drawing.Size(1117, 685);
            this.tabPage2.TabIndex = 1;
            this.tabPage2.Text = "Gestión de pedidos";
            this.tabPage2.UseVisualStyleBackColor = true;
            // 
            // panel2
            // 
            this.panel2.Controls.Add(this.button_BuscarGestionP);
            this.panel2.Controls.Add(this.txtbox_FiltrarTelefonoPedidos);
            this.panel2.Dock = System.Windows.Forms.DockStyle.Top;
            this.panel2.Location = new System.Drawing.Point(3, 3);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(1111, 79);
            this.panel2.TabIndex = 8;
            // 
            // button_BuscarGestionP
            // 
            this.button_BuscarGestionP.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(191)))), ((int)(((byte)(18)))));
            this.button_BuscarGestionP.Location = new System.Drawing.Point(252, 29);
            this.button_BuscarGestionP.Name = "button_BuscarGestionP";
            this.button_BuscarGestionP.Size = new System.Drawing.Size(127, 39);
            this.button_BuscarGestionP.TabIndex = 5;
            this.button_BuscarGestionP.Text = "Buscar";
            this.button_BuscarGestionP.UseVisualStyleBackColor = false;
            this.button_BuscarGestionP.Click += new System.EventHandler(this.button_BuscarGestionP_Click);
            // 
            // txtbox_FiltrarTelefonoPedidos
            // 
            this.txtbox_FiltrarTelefonoPedidos.Location = new System.Drawing.Point(9, 38);
            this.txtbox_FiltrarTelefonoPedidos.Name = "txtbox_FiltrarTelefonoPedidos";
            this.txtbox_FiltrarTelefonoPedidos.Size = new System.Drawing.Size(237, 26);
            this.txtbox_FiltrarTelefonoPedidos.TabIndex = 4;
            this.txtbox_FiltrarTelefonoPedidos.Tag = "NoLimpiar";
            // 
            // panel1
            // 
            this.panel1.Controls.Add(this.groupBox8);
            this.panel1.Location = new System.Drawing.Point(11, 88);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(913, 589);
            this.panel1.TabIndex = 7;
            // 
            // groupBox8
            // 
            this.groupBox8.Controls.Add(this.dataGridView_Pedidos);
            this.groupBox8.Dock = System.Windows.Forms.DockStyle.Left;
            this.groupBox8.Location = new System.Drawing.Point(0, 0);
            this.groupBox8.Name = "groupBox8";
            this.groupBox8.Size = new System.Drawing.Size(906, 589);
            this.groupBox8.TabIndex = 0;
            this.groupBox8.TabStop = false;
            this.groupBox8.Text = "Pedidos";
            // 
            // dataGridView_Pedidos
            // 
            this.dataGridView_Pedidos.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView_Pedidos.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dataGridView_Pedidos.Location = new System.Drawing.Point(3, 22);
            this.dataGridView_Pedidos.Name = "dataGridView_Pedidos";
            this.dataGridView_Pedidos.ReadOnly = true;
            this.dataGridView_Pedidos.RowHeadersWidth = 62;
            this.dataGridView_Pedidos.RowTemplate.Height = 28;
            this.dataGridView_Pedidos.Size = new System.Drawing.Size(900, 564);
            this.dataGridView_Pedidos.TabIndex = 0;
            // 
            // groupBox7
            // 
            this.groupBox7.Controls.Add(this.button_ModificarPedido);
            this.groupBox7.Controls.Add(this.button_CancelarPedido);
            this.groupBox7.Location = new System.Drawing.Point(930, 253);
            this.groupBox7.Name = "groupBox7";
            this.groupBox7.Size = new System.Drawing.Size(168, 153);
            this.groupBox7.TabIndex = 6;
            this.groupBox7.TabStop = false;
            this.groupBox7.Text = "Acciones";
            // 
            // button_ModificarPedido
            // 
            this.button_ModificarPedido.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(191)))), ((int)(((byte)(18)))));
            this.button_ModificarPedido.Location = new System.Drawing.Point(6, 25);
            this.button_ModificarPedido.Name = "button_ModificarPedido";
            this.button_ModificarPedido.Size = new System.Drawing.Size(138, 43);
            this.button_ModificarPedido.TabIndex = 1;
            this.button_ModificarPedido.Text = "Modificar";
            this.button_ModificarPedido.UseVisualStyleBackColor = false;
            this.button_ModificarPedido.Click += new System.EventHandler(this.button_ModificarPedido_Click);
            // 
            // button_CancelarPedido
            // 
            this.button_CancelarPedido.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(191)))), ((int)(((byte)(18)))));
            this.button_CancelarPedido.Location = new System.Drawing.Point(6, 85);
            this.button_CancelarPedido.Name = "button_CancelarPedido";
            this.button_CancelarPedido.Size = new System.Drawing.Size(138, 43);
            this.button_CancelarPedido.TabIndex = 2;
            this.button_CancelarPedido.Text = "Cancelar pedido ";
            this.button_CancelarPedido.UseVisualStyleBackColor = false;
            this.button_CancelarPedido.Click += new System.EventHandler(this.button_CancelarPedido_Click);
            // 
            // button_Limpiar
            // 
            this.button_Limpiar.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F);
            this.button_Limpiar.Location = new System.Drawing.Point(192, 477);
            this.button_Limpiar.Name = "button_Limpiar";
            this.button_Limpiar.Size = new System.Drawing.Size(268, 48);
            this.button_Limpiar.TabIndex = 7;
            this.button_Limpiar.Text = "Limpiar";
            this.button_Limpiar.UseVisualStyleBackColor = true;
            this.button_Limpiar.Click += new System.EventHandler(this.button_Limpiar_Click);
            // 
            // FormPedidos
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.Control;
            this.ClientSize = new System.Drawing.Size(1125, 718);
            this.Controls.Add(this.tabControl1);
            this.Name = "FormPedidos";
            this.Text = "FormPedidos";
            this.Load += new System.EventHandler(this.FormPedidos_Load);
            this.tabControl1.ResumeLayout(false);
            this.tabPage1.ResumeLayout(false);
            this.tableLayoutPanel1.ResumeLayout(false);
            this.tableLayoutPanel1.PerformLayout();
            this.groupBox4.ResumeLayout(false);
            this.groupBox2.ResumeLayout(false);
            this.groupBox2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDown_CantidadSabores)).EndInit();
            this.groupBox5.ResumeLayout(false);
            this.groupBox5.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDown_CantidadTotal)).EndInit();
            this.groupBox1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView_Carrito)).EndInit();
            this.groupBox3.ResumeLayout(false);
            this.groupBox3.PerformLayout();
            this.tabPage2.ResumeLayout(false);
            this.panel2.ResumeLayout(false);
            this.panel2.PerformLayout();
            this.panel1.ResumeLayout(false);
            this.groupBox8.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView_Pedidos)).EndInit();
            this.groupBox7.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion
        private System.Windows.Forms.Button button_GuardarPedido;
        private System.Windows.Forms.GroupBox groupBox6;
        private System.Windows.Forms.TabControl tabControl1;
        private System.Windows.Forms.TabPage tabPage1;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel1;
        private System.Windows.Forms.GroupBox groupBox4;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.Label lbl_EstadoActualCantidadEmpanada;
        private System.Windows.Forms.Button button_AgregarCyS_A_Lista;
        private System.Windows.Forms.NumericUpDown numericUpDown_CantidadSabores;
        private System.Windows.Forms.ComboBox comboBox_Sabores;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.GroupBox groupBox5;
        private System.Windows.Forms.Button button_MediaDocena;
        private System.Windows.Forms.Button button_1DocenaRapido;
        private System.Windows.Forms.NumericUpDown numericUpDown_CantidadTotal;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.Button button_BorrarFila;
        private System.Windows.Forms.DataGridView dataGridView_Carrito;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.GroupBox groupBox3;
        private System.Windows.Forms.TextBox txtbox_Direccion;
        private System.Windows.Forms.TextBox txtbox_Apellido;
        private System.Windows.Forms.TextBox txtbox_Nombre;
        private System.Windows.Forms.TextBox txtbox_NumeroTClienteRegistrarPedidos;
        private System.Windows.Forms.TabPage tabPage2;
        private System.Windows.Forms.Button button_ModificarPedido;
        private System.Windows.Forms.Button button_CancelarPedido;
        private System.Windows.Forms.Button button_BuscarGestionP;
        private System.Windows.Forms.TextBox txtbox_FiltrarTelefonoPedidos;
        private System.Windows.Forms.GroupBox groupBox7;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.GroupBox groupBox8;
        private System.Windows.Forms.DataGridView dataGridView_Pedidos;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.DataGridViewTextBoxColumn idSabor;
        private System.Windows.Forms.DataGridViewTextBoxColumn Nombre;
        private System.Windows.Forms.DataGridViewTextBoxColumn Cantidad;
        private System.Windows.Forms.DataGridViewTextBoxColumn PrecioUnit;
        private System.Windows.Forms.DataGridViewTextBoxColumn Subtotal;
        private System.Windows.Forms.Button button_Limpiar;
    }
}