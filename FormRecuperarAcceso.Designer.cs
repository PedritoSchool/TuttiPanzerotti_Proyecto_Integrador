namespace TuttiPanzerotti_Proyecto_Integrador
{
    partial class FormRecuperarAcceso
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormRecuperarAcceso));
            this.panel1 = new System.Windows.Forms.Panel();
            this.pictureBox3 = new System.Windows.Forms.PictureBox();
            this.pictureBox_Minimizar = new System.Windows.Forms.PictureBox();
            this.pictureBox_Cerrar = new System.Windows.Forms.PictureBox();
            this.button_Verificar = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.txtbox_IngresarPIN = new System.Windows.Forms.TextBox();
            this.txtbox_PInNuevo = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.txtbox_PinNuevo2 = new System.Windows.Forms.TextBox();
            this.button_GuardarPIN_Nuevo = new System.Windows.Forms.Button();
            this.panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox3)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox_Minimizar)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox_Cerrar)).BeginInit();
            this.SuspendLayout();
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.panel1.Controls.Add(this.pictureBox3);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Left;
            this.panel1.Location = new System.Drawing.Point(0, 0);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(250, 450);
            this.panel1.TabIndex = 7;
            // 
            // pictureBox3
            // 
            this.pictureBox3.Image = ((System.Drawing.Image)(resources.GetObject("pictureBox3.Image")));
            this.pictureBox3.Location = new System.Drawing.Point(22, 100);
            this.pictureBox3.Name = "pictureBox3";
            this.pictureBox3.Size = new System.Drawing.Size(207, 233);
            this.pictureBox3.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBox3.TabIndex = 0;
            this.pictureBox3.TabStop = false;
            // 
            // pictureBox_Minimizar
            // 
            this.pictureBox_Minimizar.Image = ((System.Drawing.Image)(resources.GetObject("pictureBox_Minimizar.Image")));
            this.pictureBox_Minimizar.Location = new System.Drawing.Point(694, 0);
            this.pictureBox_Minimizar.Name = "pictureBox_Minimizar";
            this.pictureBox_Minimizar.Size = new System.Drawing.Size(50, 45);
            this.pictureBox_Minimizar.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBox_Minimizar.TabIndex = 13;
            this.pictureBox_Minimizar.TabStop = false;
            this.pictureBox_Minimizar.Click += new System.EventHandler(this.pictureBox_Minimizar_Click);
            // 
            // pictureBox_Cerrar
            // 
            this.pictureBox_Cerrar.Image = ((System.Drawing.Image)(resources.GetObject("pictureBox_Cerrar.Image")));
            this.pictureBox_Cerrar.Location = new System.Drawing.Point(741, 0);
            this.pictureBox_Cerrar.Name = "pictureBox_Cerrar";
            this.pictureBox_Cerrar.Size = new System.Drawing.Size(50, 45);
            this.pictureBox_Cerrar.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBox_Cerrar.TabIndex = 12;
            this.pictureBox_Cerrar.TabStop = false;
            this.pictureBox_Cerrar.Click += new System.EventHandler(this.pictureBox_Cerrar_Click);
            // 
            // button_Verificar
            // 
            this.button_Verificar.BackColor = System.Drawing.Color.Red;
            this.button_Verificar.FlatAppearance.BorderSize = 0;
            this.button_Verificar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.button_Verificar.Location = new System.Drawing.Point(296, 172);
            this.button_Verificar.Name = "button_Verificar";
            this.button_Verificar.Size = new System.Drawing.Size(476, 40);
            this.button_Verificar.TabIndex = 10;
            this.button_Verificar.Text = "Verificar";
            this.button_Verificar.UseVisualStyleBackColor = false;
            this.button_Verificar.Click += new System.EventHandler(this.button_IniciarSesion_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 20F);
            this.label1.Location = new System.Drawing.Point(297, 57);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(454, 46);
            this.label1.TabIndex = 9;
            this.label1.Text = "RECUPERAR ACCESO";
            // 
            // txtbox_IngresarPIN
            // 
            this.txtbox_IngresarPIN.Location = new System.Drawing.Point(293, 136);
            this.txtbox_IngresarPIN.Name = "txtbox_IngresarPIN";
            this.txtbox_IngresarPIN.Size = new System.Drawing.Size(472, 26);
            this.txtbox_IngresarPIN.TabIndex = 8;
            // 
            // txtbox_PInNuevo
            // 
            this.txtbox_PInNuevo.Location = new System.Drawing.Point(298, 261);
            this.txtbox_PInNuevo.Name = "txtbox_PInNuevo";
            this.txtbox_PInNuevo.Size = new System.Drawing.Size(396, 26);
            this.txtbox_PInNuevo.TabIndex = 14;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(301, 108);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(70, 20);
            this.label2.TabIndex = 15;
            this.label2.Text = "Mascota";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(296, 237);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(88, 20);
            this.label3.TabIndex = 16;
            this.label3.Text = "Nuevo PIN ";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(293, 294);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(140, 20);
            this.label4.TabIndex = 17;
            this.label4.Text = "Ingrese de nuevo: ";
            // 
            // txtbox_PinNuevo2
            // 
            this.txtbox_PinNuevo2.Location = new System.Drawing.Point(298, 328);
            this.txtbox_PinNuevo2.Name = "txtbox_PinNuevo2";
            this.txtbox_PinNuevo2.Size = new System.Drawing.Size(396, 26);
            this.txtbox_PinNuevo2.TabIndex = 18;
            // 
            // button_GuardarPIN_Nuevo
            // 
            this.button_GuardarPIN_Nuevo.BackColor = System.Drawing.Color.Red;
            this.button_GuardarPIN_Nuevo.FlatAppearance.BorderSize = 0;
            this.button_GuardarPIN_Nuevo.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.button_GuardarPIN_Nuevo.Location = new System.Drawing.Point(298, 378);
            this.button_GuardarPIN_Nuevo.Name = "button_GuardarPIN_Nuevo";
            this.button_GuardarPIN_Nuevo.Size = new System.Drawing.Size(476, 40);
            this.button_GuardarPIN_Nuevo.TabIndex = 19;
            this.button_GuardarPIN_Nuevo.Text = "Guardar PIN nuevo";
            this.button_GuardarPIN_Nuevo.UseVisualStyleBackColor = false;
            this.button_GuardarPIN_Nuevo.Click += new System.EventHandler(this.button_GuardarPIN_Nuevo_Click);
            // 
            // FormRecuperarAcceso
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.button_GuardarPIN_Nuevo);
            this.Controls.Add(this.txtbox_PinNuevo2);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.txtbox_PInNuevo);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.pictureBox_Minimizar);
            this.Controls.Add(this.pictureBox_Cerrar);
            this.Controls.Add(this.button_Verificar);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.txtbox_IngresarPIN);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "FormRecuperarAcceso";
            this.Opacity = 0.9D;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "FormRecuperarAcceso";
            this.Load += new System.EventHandler(this.FormRecuperarAcceso_Load);
            this.MouseDown += new System.Windows.Forms.MouseEventHandler(this.FormRecuperarAcceso_MouseDown);
            this.panel1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox3)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox_Minimizar)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox_Cerrar)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.PictureBox pictureBox3;
        private System.Windows.Forms.PictureBox pictureBox_Minimizar;
        private System.Windows.Forms.PictureBox pictureBox_Cerrar;
        private System.Windows.Forms.Button button_Verificar;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox txtbox_IngresarPIN;
        private System.Windows.Forms.TextBox txtbox_PInNuevo;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.TextBox txtbox_PinNuevo2;
        private System.Windows.Forms.Button button_GuardarPIN_Nuevo;
    }
}