using System;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;
using System.Linq;
namespace TuttiPanzerotti_Proyecto_Integrador
{
    public class ReporteMensual : IDocument
    {
        private readonly decimal _totalEfectivo;
        private readonly decimal[] _efectivoSemanal;
        private readonly decimal[] _transferenciaSemanal;
        private readonly decimal _totalTransferencia;
        private readonly decimal _totalGeneral;
        private readonly int _mes; 
        private readonly int _anio;

        private readonly double _porcentajeEfectivo;
        private readonly double _porcentajeTransferencia;

        // Constructor adaptado para recibir el mes y año filtrado[cite: 45]
        public ReporteMensual(decimal [] efectivoSemanal, decimal [] transferenciaSemanal, int mes, int anio)
        {
            _efectivoSemanal = efectivoSemanal;
            _transferenciaSemanal = transferenciaSemanal;
            _totalEfectivo = efectivoSemanal.Sum();
            _totalTransferencia = transferenciaSemanal.Sum();
            _totalGeneral = _totalEfectivo + _totalTransferencia;
            _mes = mes;
            _anio = anio;

            if (_totalGeneral > 0)
            {
                _porcentajeEfectivo = (double)(_totalEfectivo / _totalGeneral) * 100;
                _porcentajeTransferencia = (double)(_totalTransferencia / _totalGeneral) * 100;
            }
            else
            {
                _porcentajeEfectivo = 0;
                _porcentajeTransferencia = 0;
            }
        }

        public DocumentMetadata GetMetadata() => DocumentMetadata.Default;
        public DocumentSettings GetSettings() => DocumentSettings.Default;

        public void Compose(IDocumentContainer container)
        {
            container.Page(page =>
            {
                page.Size(PageSizes.A4);
                page.Margin(2f, Unit.Centimetre);
                page.PageColor(Colors.White);
                page.DefaultTextStyle(x => x.FontSize(11));

                // ENCABEZADO CON MES/AÑO. 
                page.Header().Background(Colors.Red.Medium).Padding(20).Row(row =>
                {
                    row.RelativeItem().Column(column =>
                    {
                        column.Item().Text("Tutti Panzerotti").FontSize(24).Bold().FontColor(Colors.White);
                        column.Item().Text($"Informe Consolidado de Ventas - Período {_mes:00}/{_anio}").FontSize(13).FontColor(Colors.White);
                        column.Item().Text($"Fecha de emisión: {DateTime.Now:dd/MM/yyyy}").FontSize(10).FontColor(Colors.Grey.Lighten3);
                    });
                });

                page.Content().PaddingVertical(1.5f, Unit.Centimetre).Column(column =>
                {
                    column.Spacing(25);

                    // TARJETAS 
                    column.Item().Row(row =>
                    {
                        row.Spacing(12);

                        row.RelativeItem().Background(Colors.Blue.Lighten5).Padding(15).Column(c =>
                        {
                            c.Item().Text("Ganancias Transferencia").FontSize(9).Bold().FontColor(Colors.Blue.Medium);
                            c.Item().PaddingTop(4).Text($"$ {_totalTransferencia:N2}").FontSize(14).Bold().FontColor(Colors.Blue.Darken2);
                        });

                        row.RelativeItem().Background(Colors.Green.Lighten5).Padding(15).Column(c =>
                        {
                            c.Item().Text("Ganancias Efectivo").FontSize(9).Bold().FontColor(Colors.Green.Medium);
                            c.Item().PaddingTop(4).Text($"$ {_totalEfectivo:N2}").FontSize(14).Bold().FontColor(Colors.Green.Darken2);
                        });

                        row.RelativeItem().Background(Colors.Purple.Lighten5).Padding(15).Column(c =>
                        {
                            c.Item().Text("Total Acumulado").FontSize(9).Bold().FontColor(Colors.Purple.Medium);
                            c.Item().PaddingTop(4).Text($"$ {_totalGeneral:N2}").FontSize(14).Bold().FontColor(Colors.Purple.Darken2);
                        });
                    });

                    // TABLA 1: MEDIOS DE PAGO
                    column.Item().Column(c =>
                    {
                        c.Spacing(8);
                        c.Item().Text("1. Balance Financiero por Medio de Pago").FontSize(12).Bold().FontColor(Colors.Grey.Darken3);

                        c.Item().Table(table =>
                        {
                            table.ColumnsDefinition(columns =>
                            {
                                columns.RelativeColumn(2);
                                columns.RelativeColumn(2);
                                columns.RelativeColumn(1);
                            });

                            table.Header(header =>
                            {
                                header.Cell().Background(Colors.Teal.Darken3).Padding(8).Text("Medio de Pago").Bold().FontColor(Colors.White);
                                header.Cell().Background(Colors.Teal.Darken3).Padding(8).AlignRight().Text("Monto").Bold().FontColor(Colors.White);
                                header.Cell().Background(Colors.Teal.Darken3).Padding(8).AlignRight().Text("Porcentaje").Bold().FontColor(Colors.White);
                            });

                            table.Cell().BorderBottom(1).BorderColor(Colors.Grey.Lighten2).Padding(8).Text("Transferencia");
                            table.Cell().BorderBottom(1).BorderColor(Colors.Grey.Lighten2).Padding(8).AlignRight().Text($"$ {_totalTransferencia:N2}");
                            table.Cell().BorderBottom(1).BorderColor(Colors.Grey.Lighten2).Padding(8).AlignRight().Text($"{_porcentajeTransferencia:F1}%");

                            table.Cell().BorderBottom(1).BorderColor(Colors.Grey.Lighten2).Padding(8).Text("Efectivo");
                            table.Cell().BorderBottom(1).BorderColor(Colors.Grey.Lighten2).Padding(8).AlignRight().Text($"$ {_totalEfectivo:N2}");
                            table.Cell().BorderBottom(1).BorderColor(Colors.Grey.Lighten2).Padding(8).AlignRight().Text($"{_porcentajeEfectivo:F1}%");

                            table.Cell().Background(Colors.Grey.Lighten4).Padding(8).Text("Total Financiero").Bold();
                            table.Cell().Background(Colors.Grey.Lighten4).Padding(8).AlignRight().Text($"$ {_totalGeneral:N2}").Bold();
                            table.Cell().Background(Colors.Grey.Lighten4).Padding(8).AlignRight().Text("100%").Bold();
                        });
                    });

                    // TABLA 2: RENDIMIENTO SEMANAL
                    column.Item().Column(c =>
                    {
                        c.Spacing(8);
                        c.Item().Text("2. Rendimiento Operativo Semanal").FontSize(12).Bold().FontColor(Colors.Grey.Darken3);

                        c.Item().Table(table =>
                        {
                            table.ColumnsDefinition(columns =>
                            {
                                columns.RelativeColumn(2);
                                columns.RelativeColumn(2);
                                columns.RelativeColumn(2);
                                columns.RelativeColumn(2);
                            });

                            table.Header(header =>
                            {
                                header.Cell().Background(Colors.Red.Darken2).Padding(7).Text("Período / Semana").Bold().FontColor(Colors.White);
                                header.Cell().Background(Colors.Red.Darken2).Padding(7).AlignRight().Text("Efectivo").Bold().FontColor(Colors.White);
                                header.Cell().Background(Colors.Red.Darken2).Padding(7).AlignRight().Text("Transferencia").Bold().FontColor(Colors.White);
                                header.Cell().Background(Colors.Red.Darken2).Padding(7).AlignRight().Text("Subtotal").Bold().FontColor(Colors.White);
                            });

                            int diasMes = DateTime.DaysInMonth(_anio, _mes);
                            int offset = ((int)new DateTime(_anio, _mes, 1).DayOfWeek + 6) % 7;
                            int cantSemanas = (diasMes - 1 + offset) / 7 + 1;

                            for (int i = 0; i < cantSemanas; i++)
                            {
                                int desde = Math.Max(1, i * 7 - offset + 1);
                                int hasta = Math.Min(diasMes, (i + 1) * 7 - offset);
                                decimal ef = _efectivoSemanal[i];
                                decimal tr = _transferenciaSemanal[i];

                                table.Cell().BorderBottom(1).BorderColor(Colors.Grey.Lighten2).Padding(7).Text($"Semana {i + 1} (días {desde}-{hasta})");
                                table.Cell().BorderBottom(1).BorderColor(Colors.Grey.Lighten2).Padding(7).AlignRight().Text($"$ {ef:N2}");
                                table.Cell().BorderBottom(1).BorderColor(Colors.Grey.Lighten2).Padding(7).AlignRight().Text($"$ {tr:N2}");
                                table.Cell().BorderBottom(1).BorderColor(Colors.Grey.Lighten2).Padding(7).AlignRight().Text($"$ {(ef + tr):N2}");
                            }
                        });
                    });

                    // BANNER FINAL
                    column.Item().Background(Colors.Green.Lighten4).Padding(12).AlignRight()
                        .Text($"Monto Total Recaudado en el Mes: $ {_totalGeneral:N2}")
                        .FontSize(13).Bold().FontColor(Colors.Green.Darken3);
                });

                // PIE DE PÁGINA
                page.Footer().AlignCenter().Text(x =>
                {
                    x.Span("Página ");
                    x.CurrentPageNumber();
                    x.Span(" de ");
                    x.TotalPages();
                });
            });
        }
    }
}