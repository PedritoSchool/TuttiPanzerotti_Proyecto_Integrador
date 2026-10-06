    namespace TuttiPanzerotti_Proyecto_Integrador
{
    partial class FormConfiguracion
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
            this.txtbox_IngresarPrecioUnitarioEmpanadas = new System.Windows.Forms.TextBox();
            this.button_GuardarPrecioUnitarioE = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // txtbox_IngresarPrecioUnitarioEmpanadas
            // 
            this.txtbox_IngresarPrecioUnitarioEmpanadas.Location = new System.Drawing.Point(20, 43);
            this.txtbox_IngresarPrecioUnitarioEmpanadas.Name = "txtbox_IngresarPrecioUnitarioEmpanadas";
            this.txtbox_IngresarPrecioUnitarioEmpanadas.Size = new System.Drawing.Size(278, 31);
            this.txtbox_IngresarPrecioUnitarioEmpanadas.TabIndex = 0;
            // 
            // button_GuardarPrecioUnitarioE
            // 
            this.button_GuardarPrecioUnitarioE.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(191)))), ((int)(((byte)(18)))));
            this.button_GuardarPrecioUnitarioE.Location = new System.Drawing.Point(48, 92);
            this.button_GuardarPrecioUnitarioE.Name = "button_GuardarPrecioUnitarioE";
            this.button_GuardarPrecioUnitarioE.Size = new System.Drawing.Size(215, 41);
            this.button_GuardarPrecioUnitarioE.TabIndex = 1;
            this.button_GuardarPrecioUnitarioE.Text = "Guardar Precio Unitario";
            this.button_GuardarPrecioUnitarioE.UseVisualStyleBackColor = false;
            this.button_GuardarPrecioUnitarioE.Click += new System.EventHandler(this.button_GuardarPrecioUnitarioE_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(14, 13);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(297, 25);
            this.label1.TabIndex = 2;
            this.label1.Text = "Ingrese Precio Unitario (Empanadas)";
            // 
            // FormConfiguracion
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(10F, 25F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.Control;
            this.ClientSize = new System.Drawing.Size(310, 162);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.button_GuardarPrecioUnitarioE);
            this.Controls.Add(this.txtbox_IngresarPrecioUnitarioEmpanadas);
            this.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.Name = "FormConfiguracion";
            this.Text = "Configuración";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TextBox txtbox_IngresarPrecioUnitarioEmpanadas;
        private System.Windows.Forms.Button button_GuardarPrecioUnitarioE;
        private System.Windows.Forms.Label label1;
    }
}