using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Security.Cryptography;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;

namespace TuttiPanzerotti_Proyecto_Integrador
{
    public static class SeguridadPin
    {
        public static string NormalizarTexto(string texto) 
        {
            if (string.IsNullOrWhiteSpace(texto))
            {
                return string.Empty;
            }
            string sinEspacios = texto.Trim().Replace(" ", "").ToLowerInvariant();
            string normalizado = sinEspacios.Normalize(NormalizationForm.FormD);
            StringBuilder sb = new StringBuilder();
            foreach (char c in normalizado) 
            {
                if (CharUnicodeInfo.GetUnicodeCategory(c) != UnicodeCategory.NonSpacingMark) 
                {
                    sb.Append(c);
                }
            }
            return sb.ToString().Normalize(NormalizationForm.FormC);

            
        }
        public static string HashearSHA256(string textoPlano) 
        {
            using (SHA256 sha256 = SHA256.Create()) 
            {
                byte[] bytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(textoPlano));
                StringBuilder sb = new StringBuilder();
                foreach (byte b in bytes) 
                {
                    sb.Append(b.ToString("x2"));
                }
                return sb.ToString();
            }
        }

    }
}
