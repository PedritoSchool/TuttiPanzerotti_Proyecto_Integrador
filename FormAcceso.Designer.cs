namespace TuttiPanzerotti_Proyecto_Integrador
{
    partial class FormAcceso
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

        #region Código generado por el Diseñador de Windows Forms

        /// <summary>
        /// Método necesario para admitir el Diseñador. No se puede modificar
        /// el contenido de este método con el editor de código.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormAcceso));
            this.panel1 = new System.Windows.Forms.Panel();
            this.pictureBox3 = new System.Windows.Forms.PictureBox();
            this.txtbox_IngresarPIN = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.button_IniciarSesion = new System.Windows.Forms.Button();
            this.linkLabel_Pin_Olvidado = new System.Windows.Forms.LinkLabel();
            this.pictureBox_Cerrar = new System.Windows.Forms.PictureBox();
            this.pictureBox_Minimizar = new System.Windows.Forms.PictureBox();
            this.panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox3)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox_Cerrar)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox_Minimizar)).BeginInit();
            this.SuspendLayout();
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.panel1.Controls.Add(this.pictureBox3);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Left;
            this.panel1.Location = new System.Drawing.Point(0, 0);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(250, 330);
            this.panel1.TabIndex = 0;
            // 
            // pictureBox3
            // 
            this.pictureBox3.Image = ((System.Drawing.Image)(resources.GetObject("pictureBox3.Image")));
            this.pictureBox3.Location = new System.Drawing.Point(19, 28);
            this.pictureBox3.Name = "pictureBox3";
            this.pictureBox3.Size = new System.Drawing.Size(207, 233);
            this.pictureBox3.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBox3.TabIndex = 0;
            this.pictureBox3.TabStop = false;
            // 
            // txtbox_IngresarPIN
            // 
            this.txtbox_IngresarPIN.Location = new System.Drawing.Point(296, 131);
            this.txtbox_IngresarPIN.Name = "txtbox_IngresarPIN";
            this.txtbox_IngresarPIN.Size = new System.Drawing.Size(396, 26);
            this.txtbox_IngresarPIN.TabIndex = 1;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 20F);
            this.label1.Location = new System.Drawing.Point(425, 25);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(143, 46);
            this.label1.TabIndex = 2;
            this.label1.Text = "LOGIN";
            // 
            // button_IniciarSesion
            // 
            this.button_IniciarSesion.BackColor = System.Drawing.Color.Red;
            this.button_IniciarSesion.FlatAppearance.BorderSize = 0;
            this.button_IniciarSesion.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.button_IniciarSesion.Location = new System.Drawing.Point(280, 226);
            this.button_IniciarSesion.Name = "button_IniciarSesion";
            this.button_IniciarSesion.Size = new System.Drawing.Size(476, 40);
            this.button_IniciarSesion.TabIndex = 3;
            this.button_IniciarSesion.Text = "Iniciar sesión";
            this.button_IniciarSesion.UseVisualStyleBackColor = false;
            this.button_IniciarSesion.Click += new System.EventHandler(this.button_IniciarSesion_Click);
            // 
            // linkLabel_Pin_Olvidado
            // 
            this.linkLabel_Pin_Olvidado.AutoSize = true;
            this.linkLabel_Pin_Olvidado.LinkColor = System.Drawing.Color.Gray;
            this.linkLabel_Pin_Olvidado.Location = new System.Drawing.Point(444, 287);
            this.linkLabel_Pin_Olvidado.Name = "linkLabel_Pin_Olvidado";
            this.linkLabel_Pin_Olvidado.Size = new System.Drawing.Size(140, 20);
            this.linkLabel_Pin_Olvidado.TabIndex = 4;
            this.linkLabel_Pin_Olvidado.TabStop = true;
            this.linkLabel_Pin_Olvidado.Text = "¿Olvidaste tu PIN?";
            this.linkLabel_Pin_Olvidado.LinkClicked += new System.Windows.Forms.LinkLabelLinkClickedEventHandler(this.linkLabel_Pin_Olvidado_LinkClicked);
            // 
            // pictureBox_Cerrar
            // 
            this.pictureBox_Cerrar.Image = ((System.Drawing.Image)(resources.GetObject("pictureBox_Cerrar.Image")));
            this.pictureBox_Cerrar.Location = new System.Drawing.Point(732, 0);
            this.pictureBox_Cerrar.Name = "pictureBox_Cerrar";
            this.pictureBox_Cerrar.Size = new System.Drawing.Size(50, 45);
            this.pictureBox_Cerrar.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBox_Cerrar.TabIndex = 5;
            this.pictureBox_Cerrar.TabStop = false;
            this.pictureBox_Cerrar.Click += new System.EventHandler(this.pictureBox_Cerrar_Click);
            // 
            // pictureBox_Minimizar
            // 
            this.pictureBox_Minimizar.Image = ((System.Drawing.Image)(resources.GetObject("pictureBox_Minimizar.Image")));
            this.pictureBox_Minimizar.Location = new System.Drawing.Point(685, 0);
            this.pictureBox_Minimizar.Name = "pictureBox_Minimizar";
            this.pictureBox_Minimizar.Size = new System.Drawing.Size(50, 45);
            this.pictureBox_Minimizar.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBox_Minimizar.TabIndex = 6;
            this.pictureBox_Minimizar.TabStop = false;
            this.pictureBox_Minimizar.Click += new System.EventHandler(this.pictureBox_Minimizar_Click);
            // 
            // FormAcceso
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(232)))), ((int)(((byte)(243)))), ((int)(((byte)(232)))));
            this.ClientSize = new System.Drawing.Size(780, 330);
            this.Controls.Add(this.pictureBox_Minimizar);
            this.Controls.Add(this.pictureBox_Cerrar);
            this.Controls.Add(this.linkLabel_Pin_Olvidado);
            this.Controls.Add(this.button_IniciarSesion);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.txtbox_IngresarPIN);
            this.Controls.Add(this.panel1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "FormAcceso";
            this.Opacity = 0.9D;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = " ";
            this.MouseDown += new System.Windows.Forms.MouseEventHandler(this.FormAcceso_MouseDown);
            this.panel1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox3)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox_Cerrar)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox_Minimizar)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.TextBox txtbox_IngresarPIN;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button button_IniciarSesion;
        private System.Windows.Forms.LinkLabel linkLabel_Pin_Olvidado;
        private System.Windows.Forms.PictureBox pictureBox_Cerrar;
        private System.Windows.Forms.PictureBox pictureBox_Minimizar;
        private System.Windows.Forms.PictureBox pictureBox3;
    }
}

