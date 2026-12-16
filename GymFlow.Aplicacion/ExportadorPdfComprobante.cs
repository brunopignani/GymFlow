using GymFlow.Dominio;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;

namespace GymFlow.Aplicacion
{
    public static class ExportadorPdfComprobante
    {
        private static readonly CultureInfo CulturaAr = CultureInfo.GetCultureInfo("es-AR");

        static ExportadorPdfComprobante()
        {
            QuestPDF.Settings.License = LicenseType.Community;
        }

        public static byte[] GenerarPdf(Comprobante comprobante, Cliente cliente)
        {
            if (comprobante == null)
            {
                throw new ArgumentNullException(nameof(comprobante));
            }

            if (cliente == null)
            {
                throw new ArgumentNullException(nameof(cliente));
            }

            string tituloComprobante = ObtenerTituloComprobante(comprobante);
            string numero = string.IsNullOrWhiteSpace(comprobante.Numero) ? "S/N" : comprobante.Numero;
            string nombreCliente = ((cliente.Apellido ?? string.Empty) + ", " + (cliente.Nombre ?? string.Empty)).Trim(' ', ',');
            string fechaEmision = comprobante.FechaEmision.ToString("dd/MM/yyyy", CulturaAr);
            string totalFormateado = "$ " + comprobante.Total.ToString("#,##0.00", CulturaAr);
            string fechaImpresion = DateTime.Now.ToString("dd/MM/yyyy HH:mm", CulturaAr);
            List<(string Concepto, string Valor)> filasDetalle = ConstruirFilasDetalle(comprobante);

            Document documento = Document.Create(container =>
            {
                container.Page(page =>
                {
                    page.Size(PageSizes.A4);
                    page.Margin(40);
                    page.PageColor(Colors.White);
                    page.DefaultTextStyle(x => x.FontSize(10.5f).FontColor(Colors.Grey.Darken4));

                    page.Header().Column(col =>
                    {
                        col.Item().Row(row =>
                        {
                            row.RelativeItem().Column(left =>
                            {
                                left.Item().Text("GymFlow").FontSize(22).Bold().FontColor(Colors.Blue.Darken3);
                                left.Item().Text("Sistema de Gestión de Gimnasio").FontSize(9.5f).FontColor(Colors.Grey.Darken1);
                            });

                            row.ConstantItem(220).Border(1).BorderColor(Colors.Blue.Darken2).Background(Colors.Blue.Lighten5).Padding(10).Column(right =>
                            {
                                right.Item().AlignRight().Text(tituloComprobante.ToUpperInvariant()).FontSize(11).Bold().FontColor(Colors.Blue.Darken3);
                                right.Item().AlignRight().Text("N° " + numero).FontSize(13).Bold().FontColor(Colors.Black);
                                right.Item().AlignRight().Text("Fecha de emisión: " + fechaEmision).FontSize(9).FontColor(Colors.Grey.Darken2);
                            });
                        });

                        col.Item().PaddingTop(12).LineHorizontal(1.5f).LineColor(Colors.Blue.Darken2);
                    });

                    page.Content().PaddingVertical(18).Column(col =>
                    {
                        col.Spacing(16);

                        // Bloque de datos del socio
                        col.Item().Border(1).BorderColor(Colors.Grey.Lighten2).Background(Colors.Grey.Lighten4).Padding(12).Column(socio =>
                        {
                            socio.Spacing(4);
                            socio.Item().Text("DATOS DEL SOCIO").FontSize(9.5f).Bold().FontColor(Colors.Blue.Darken3);
                            socio.Item().Text(t =>
                            {
                                t.Span("Socio: ").SemiBold();
                                t.Span(string.IsNullOrWhiteSpace(nombreCliente) ? "—" : nombreCliente);
                            });
                            socio.Item().Text(t =>
                            {
                                t.Span("DNI: ").SemiBold();
                                t.Span(cliente.Dni.ToString(CultureInfo.InvariantCulture));
                            });

                            if (!string.IsNullOrWhiteSpace(cliente.Telefono))
                            {
                                socio.Item().Text(t =>
                                {
                                    t.Span("Teléfono: ").SemiBold();
                                    t.Span(cliente.Telefono.Trim());
                                });
                            }
                        });

                        // Tabla de detalle
                        col.Item().Text("DETALLE DEL COMPROBANTE").FontSize(10).Bold().FontColor(Colors.Blue.Darken3);

                        col.Item().Table(table =>
                        {
                            table.ColumnsDefinition(columns =>
                            {
                                columns.ConstantColumn(180);
                                columns.RelativeColumn();
                            });

                            table.Header(header =>
                            {
                                header.Cell().Background(Colors.Blue.Darken3).Padding(8).Text("Concepto").FontColor(Colors.White).Bold();
                                header.Cell().Background(Colors.Blue.Darken3).Padding(8).Text("Descripción").FontColor(Colors.White).Bold();
                            });

                            for (int i = 0; i < filasDetalle.Count; i++)
                            {
                                string bg = i % 2 == 0 ? Colors.White : Colors.Grey.Lighten4;
                                table.Cell().Background(bg).BorderBottom(0.5f).BorderColor(Colors.Grey.Lighten2).Padding(8).Text(filasDetalle[i].Concepto).SemiBold();
                                table.Cell().Background(bg).BorderBottom(0.5f).BorderColor(Colors.Grey.Lighten2).Padding(8).Text(filasDetalle[i].Valor);
                            }
                        });

                        // Total destacado
                        col.Item().AlignRight().Width(240).Border(1.5f).BorderColor(Colors.Blue.Darken2).Background(Colors.Blue.Lighten5).Padding(12).Row(row =>
                        {
                            row.RelativeItem().Text(ObtenerEtiquetaTotal(comprobante)).FontSize(11).Bold().FontColor(Colors.Blue.Darken3);
                            row.AutoItem().Text(totalFormateado).FontSize(13).Bold().FontColor(Colors.Black);
                        });
                    });

                    page.Footer().Column(col =>
                    {
                        col.Item().LineHorizontal(0.5f).LineColor(Colors.Grey.Lighten1);
                        col.Item().PaddingTop(6).Row(row =>
                        {
                            row.RelativeItem().Text("Documento interno no válido como factura fiscal").FontSize(8.5f).Italic().FontColor(Colors.Grey.Darken1);
                            row.AutoItem().Text("Impreso el " + fechaImpresion).FontSize(8.5f).FontColor(Colors.Grey.Darken1);
                        });
                    });
                });
            });

            return documento.GeneratePdf();
        }

        public static void GuardarPdf(string rutaArchivo, Comprobante comprobante, Cliente cliente)
        {
            if (string.IsNullOrWhiteSpace(rutaArchivo))
            {
                throw new ArgumentException("Debe especificar una ruta de archivo válida.", nameof(rutaArchivo));
            }

            byte[] bytes = GenerarPdf(comprobante, cliente);
            File.WriteAllBytes(rutaArchivo, bytes);
        }

        private static string ObtenerTituloComprobante(Comprobante comprobante)
        {
            if (comprobante is ReciboPago)
            {
                return "Recibo de pago";
            }

            if (comprobante is NotaVenta)
            {
                return "Nota de venta";
            }

            if (comprobante is NotaCredito)
            {
                return "Nota de crédito";
            }

            if (comprobante is AjusteCuenta)
            {
                return "Ajuste de cuenta";
            }

            return "Comprobante";
        }

        private static string ObtenerEtiquetaTotal(Comprobante comprobante)
        {
            return comprobante is NotaCredito ? "IMPORTE ACREDITADO" : "IMPORTE TOTAL";
        }

        private static List<(string Concepto, string Valor)> ConstruirFilasDetalle(Comprobante comprobante)
        {
            List<(string Concepto, string Valor)> filas = new List<(string, string)>();

            if (comprobante is ReciboPago recibo)
            {
                filas.Add(("Tipo de comprobante", "Recibo de pago"));
                filas.Add(("Método de pago", string.IsNullOrWhiteSpace(recibo.MetodoPago) ? "—" : recibo.MetodoPago.Trim()));
                filas.Add(("Empleado emisor", FormatearEmpleado(recibo.Empleado, recibo.EmpleadoId)));
                filas.Add(("Concepto", "Cobro de cuota / cuenta corriente"));
            }
            else if (comprobante is NotaVenta notaVenta)
            {
                string periodo = notaVenta.Periodo != default
                    ? notaVenta.Periodo.ToString("MMMM yyyy", CulturaAr)
                    : notaVenta.FechaEmision.ToString("MMMM yyyy", CulturaAr);
                string nombreCuota = notaVenta.CuotaCliente?.Cuota?.Nombre ?? CuotaServicio.NombreCuotaMensual;

                filas.Add(("Tipo de comprobante", "Nota de venta"));
                filas.Add(("Período facturado", CultureInfo.CurrentCulture.TextInfo.ToTitleCase(periodo)));
                filas.Add(("Detalle", "Cuota " + nombreCuota));
            }
            else if (comprobante is NotaCredito notaCredito)
            {
                filas.Add(("Tipo de comprobante", "Nota de crédito"));
                string nvAsociada = notaCredito.NotaVenta != null && !string.IsNullOrWhiteSpace(notaCredito.NotaVenta.Numero)
                    ? notaCredito.NotaVenta.Numero
                    : (notaCredito.NotaVentaId > 0 ? "Nota de venta #" + notaCredito.NotaVentaId : "—");
                filas.Add(("Nota de venta asociada", nvAsociada));
                filas.Add(("Motivo de bonificación", string.IsNullOrWhiteSpace(notaCredito.Motivo) ? "—" : notaCredito.Motivo.Trim()));
            }
            else if (comprobante is AjusteCuenta ajuste)
            {
                filas.Add(("Tipo de comprobante", "Ajuste de cuenta"));
                filas.Add(("Motivo del ajuste", string.IsNullOrWhiteSpace(ajuste.Motivo) ? "—" : ajuste.Motivo.Trim()));
                filas.Add(("Empleado responsable", FormatearEmpleado(ajuste.Empleado, ajuste.EmpleadoId)));
            }
            else
            {
                filas.Add(("Tipo de comprobante", "Comprobante general"));
            }

            return filas;
        }

        private static string FormatearEmpleado(Empleado empleado, int empleadoId)
        {
            if (empleado != null)
            {
                string nombre = ((empleado.Apellido ?? string.Empty) + " " + (empleado.Nombre ?? string.Empty)).Trim();
                if (!string.IsNullOrWhiteSpace(nombre))
                {
                    return nombre + " (N° " + empleado.Id + ")";
                }
            }

            return empleadoId > 0 ? "Empleado N° " + empleadoId : "—";
        }
    }
}
