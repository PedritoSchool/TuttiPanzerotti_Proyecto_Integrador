using Newtonsoft.Json.Linq;
using QRCoder;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Microsoft.Web.WebView2.WinForms;

namespace TuttiPanzerotti_Proyecto_Integrador
{
    public partial class FormLogistica : Form
    {
        private static readonly HttpClient _httpClient = new HttpClient
        {
            Timeout = TimeSpan.FromSeconds(15)
        };
        private const string GEMINI_MODEL = "gemini-3.8-flash";
        private const string DIRECCION_LOCAL = "1924 José Ingenieros, San Francisco, Córdoba";

        private string _ultimaUrlRuta = string.Empty;
        private WebView2 webView2;

        private class PedidoRuta
        {
            public int Numero { get; set; }
            public string Cliente { get; set; }
            public string Direccion { get; set; }
        }

        public FormLogistica()
        {
            InitializeComponent();
        }

        private void FormLogistica_Load(object sender, EventArgs e)
        {
            dataGridView1.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridView1.MultiSelect = true;
            dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            webView2 = new WebView2
            {
                Location = webBrowser1.Location,
                Size = webBrowser1.Size,
                Anchor = webBrowser1.Anchor,
                Dock = webBrowser1.Dock,
            };
            webBrowser1.Parent.Controls.Add(webView2);
            webView2.BringToFront();
            webBrowser1.Visible = false;

            CargarGrillaPedidoDireccion();
        }

       

        private void CargarGrillaPedidoDireccion()
        {
            string consultaPedidosConDireccion = @"SELECT p.idPedido, 
       c.Nombre || ' ' || c.Apellido AS Cliente,
       c.Direccion AS Dirección,
       c.NumeroDeTelefono AS Teléfono,
       p.CantidadTotal AS Cantidad, 
       GROUP_CONCAT(s.Nombre || '(' || dp.Cantidad || ')', ', ') AS DetalleSabores,
       CASE 
           WHEN EXISTS (SELECT 1 FROM Ventas v WHERE v.idPedidos = p.idPedido AND v.Estado = 1) 
           THEN 'Pagado' 
           ELSE 'Cobrar al entregar' 
       END AS EstadoPago,
       p.Fecha, 
       p.Estado
    FROM Pedidos p
    INNER JOIN Clientes c ON p.idCliente = c.idCliente
    LEFT JOIN (SELECT idPedido, idSabor, SUM(Cantidad) AS Cantidad
           FROM Detalle_Pedidos
           GROUP BY idPedido, idSabor) dp ON p.idPedido = dp.idPedido
    LEFT JOIN Sabores s ON dp.idSabor = s.idSabor
    WHERE p.Estado NOT IN ('Cancelado', 'Entregado')
    GROUP BY p.idPedido, c.Nombre, c.Apellido, c.Direccion, c.NumeroDeTelefono, p.CantidadTotal, p.Fecha, p.Estado
    ORDER BY p.Fecha DESC;";

            CodigoRepetitivoSolucion.CargarDatosGrilla(dataGridView1, consultaPedidosConDireccion);

            if (dataGridView1.Columns.Contains("idPedido"))
            {
                dataGridView1.Columns["idPedido"].Visible = false;
            }
            dataGridView1.ClearSelection();
        }

        private List<PedidoRuta> LeerPedidoDeGrilla()
        {
            var lista = new List<PedidoRuta>();
            int numero = 1;

            var filasSeleccionadas = dataGridView1.SelectedRows
                .Cast<DataGridViewRow>()
                .Where(f => !f.IsNewRow)
                .OrderBy(f => f.Index);

            foreach (DataGridViewRow fila in filasSeleccionadas)
            {
                string direccion = fila.Cells["Dirección"].Value?.ToString()?.Trim();
                if (!string.IsNullOrWhiteSpace(direccion))
                {
                    lista.Add(new PedidoRuta
                    {
                        Numero = numero++,
                        Cliente = fila.Cells["Cliente"].Value?.ToString()?.Trim() ?? string.Empty,
                        Direccion = direccion
                    });
                }
            }

            return lista;
        }

        private string ConstruirPromptRuta(List<PedidoRuta> pedidos)
        {
            var sb = new StringBuilder();
            sb.AppendLine("Sos un asistente de logística en San Francisco, Córdoba, Argentina.");
            sb.AppendLine($"Punto de partida (local): {DIRECCION_LOCAL}");
            sb.AppendLine("Direcciones de entrega:");

            foreach (var p in pedidos)
            {
                sb.AppendLine($"{p.Numero}. {p.Direccion}, San Francisco, Córdoba, Argentina");
            }

            sb.AppendLine("Devolvé ÚNICAMENTE los números de las direcciones ordenados de la más cercana/conveniente a la más lejana, separados por coma (ejemplo: 2,1,3). No escribas nada más.");
            return sb.ToString();
        }

        private async Task<string> ObtenerOrdenDesdeGeminiAsync(string prompt)
        {
            string apiKey = Environment.GetEnvironmentVariable("GEMINI_API_KEY");
            if (string.IsNullOrWhiteSpace(apiKey))
            {
                throw new InvalidOperationException(
                    "Falta configurar la variable de entorno GEMINI_API_KEY (y reiniciar Visual Studio).");
            }

            string url = $"https://generativelanguage.googleapis.com/v1beta/models/{GEMINI_MODEL}:generateContent";

            var cuerpo = new
            {
                contents = new[]
            {
                    new { parts = new[] { new { text = prompt } } }
              },
            generationConfig = new
             {
               temperature = 0,
               thinkingConfig = new { thinkingLevel = "low" }
             }
            };
            string json = Newtonsoft.Json.JsonConvert.SerializeObject(cuerpo);

            using (var request = new HttpRequestMessage(HttpMethod.Post, url))
            {
                request.Headers.Add("x-goog-api-key", apiKey);
                request.Content = new StringContent(json, Encoding.UTF8, "application/json");

                using (HttpResponseMessage respuesta = await _httpClient.SendAsync(request))
                {
                    string textoRespuesta = await respuesta.Content.ReadAsStringAsync();

                    if (!respuesta.IsSuccessStatusCode)
                    {
                        throw new Exception($"Gemini respondió {(int)respuesta.StatusCode}: {textoRespuesta}");
                    }

                    JObject obj = JObject.Parse(textoRespuesta);
                    JToken textoToken = obj.SelectToken("candidates[0].content.parts[0].text");
                    return textoToken?.ToString()?.Trim() ?? string.Empty;
                }
            }
        }

        private string ConstruirUrlGoogleMapsConcatenada(List<PedidoRuta> pedidos, string ordenTexto)
        {
            var ordenados = new List<PedidoRuta>();

            if (!string.IsNullOrWhiteSpace(ordenTexto))
            {
                string[] tokens = ordenTexto.Split(new[] { ',', ';', '\n', '\r', ' ' }, StringSplitOptions.RemoveEmptyEntries);
                foreach (string token in tokens)
                {
                    if (int.TryParse(token.Trim(), out int num))
                    {
                        var pedido = pedidos.FirstOrDefault(x => x.Numero == num);
                        if (pedido != null && !ordenados.Contains(pedido))
                        {
                            ordenados.Add(pedido);
                        }
                    }
                }
            }

            foreach (var p in pedidos)
            {
                if (!ordenados.Contains(p))
                {
                    ordenados.Add(p);
                }
            }

            var urlBuilder = new StringBuilder("https://www.google.com/maps/dir/");
            urlBuilder.Append(Uri.EscapeDataString(DIRECCION_LOCAL));

            foreach (var p in ordenados)
            {
                string dirCompleta = $"{p.Direccion}, San Francisco, Córdoba, Argentina";
                urlBuilder.Append("/");
                urlBuilder.Append(Uri.EscapeDataString(dirCompleta));
            }

            return urlBuilder.ToString();
        }
        private async Task AbrirMapaEnFormulario(string url) 
        {
            await webView2.EnsureCoreWebView2Async();
            webView2.CoreWebView2.Navigate(url);
        }

        private void MostrarQr(string url)
        {
            using (var generador = new QRCodeGenerator())
            using (QRCodeData datos = generador.CreateQrCode(url, QRCodeGenerator.ECCLevel.L))
            using (var qr = new QRCode(datos))
            {
                pictureBoxQR.Image?.Dispose();
                pictureBoxQR.Image = qr.GetGraphic(10);
                pictureBoxQR.SizeMode = PictureBoxSizeMode.Zoom;
            }
        }

        private async void button_GenerarRutaOptimizada_Click(object sender, EventArgs e)
        {
            var pedidos = LeerPedidoDeGrilla();
            if (pedidos.Count == 0)
            {
                MessageBox.Show("Seleccioná al menos un pedido con dirección en la grilla.",
                    "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            button_GenerarRutaOptimizada.Enabled = false;
            string respuestaIa = string.Empty;

            try
            {
                string prompt = ConstruirPromptRuta(pedidos);
                respuestaIa = await ObtenerOrdenDesdeGeminiAsync(prompt);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"No se pudo consultar a Gemini; se mostrará Google Maps con el orden actual. Detalle: {ex.Message}",
                    "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            finally
            {
                button_GenerarRutaOptimizada.Enabled = true;
            }

            string urlMaps = ConstruirUrlGoogleMapsConcatenada(pedidos, respuestaIa);
            _ultimaUrlRuta = urlMaps;

            try
            {
                MostrarQr(urlMaps);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"No se pudo generar el código QR.Detalle: {ex.Message}",
                    "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            try
            {
                await AbrirMapaEnFormulario(urlMaps);
            }
            catch (Exception ex) 
            {
                MessageBox.Show($"No se pudo mostrar el mapa. Detalle: {ex.Message}",
                "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }
        private void button6_Click(object sender, EventArgs e)
        {
            if (CodigoRepetitivoSolucion.MarcarPedidoComoEntregado(dataGridView1))
            {
                CargarGrillaPedidoDireccion();
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(_ultimaUrlRuta))
            {
                MessageBox.Show("Primero generá la ruta optimizada.", "Aviso",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            string enlace = "https://wa.me/?text=" +
                Uri.EscapeDataString("Ruta de entrega: " + _ultimaUrlRuta);

            Process.Start(new ProcessStartInfo
            {
                FileName = enlace,
                UseShellExecute = true
            });
        }
    }
}