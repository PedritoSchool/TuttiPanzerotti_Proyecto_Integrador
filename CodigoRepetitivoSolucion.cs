using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace TuttiPanzerotti_Proyecto_Integrador
{
    public static class CodigoRepetitivoSolucion
    {
        public static void AplicarTextoInvisible(TextBox cajadetexto, string textoInvisible, bool esContraseña) 
        {
            cajadetexto.Text = textoInvisible;
            cajadetexto.ForeColor = System.Drawing.Color.Gray;
            if (esContraseña)
            {
                cajadetexto.UseSystemPasswordChar = true;
            }   

            cajadetexto.Enter += (sender, e) =>
            {
                if (cajadetexto.Text == textoInvisible)
                {
                    cajadetexto.Text = "";
                    cajadetexto.ForeColor = System.Drawing.Color.Black;
                    if (esContraseña)
                    {
                        cajadetexto.UseSystemPasswordChar = true;
                    }
                }
            };

            cajadetexto.Leave += (sender, e) =>
            {
                if (string.IsNullOrWhiteSpace(cajadetexto.Text))
                {
                    cajadetexto.Text = textoInvisible;
                    cajadetexto.ForeColor = System.Drawing.Color.Gray;
                    if (esContraseña)
                    {
                        cajadetexto.UseSystemPasswordChar = false;
                    }
                }
            };

            cajadetexto.Leave += (sender, e) =>
            {
                if (string.IsNullOrWhiteSpace(cajadetexto.Text))
                {
                    cajadetexto.Text = textoInvisible;
                    cajadetexto.ForeColor = System.Drawing.Color.Gray;
                    if (esContraseña)
                    {
                        cajadetexto.UseSystemPasswordChar = false;
                    }
                }
            };


        }
    }
}
