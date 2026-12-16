using GymFlow.Aplicacion;
using GymFlow.Dominio;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.Text;

namespace GymFlow.Tests
{
    [TestClass]
    public class ExportadorPdfComprobanteTests
    {
        private static Cliente CrearClienteEjemplo()
        {
            return new Cliente
            {
                Id = 1,
                Dni = 32100001,
                Nombre = "Lucía",
                Apellido = "Fernández",
                Telefono = "3415102001"
            };
        }

        private static void AssertPdfValido(byte[] bytes)
        {
            Assert.IsNotNull(bytes);
            Assert.IsTrue(bytes.Length > 500, "El PDF generado debe contener datos reales.");
            string cabecera = Encoding.ASCII.GetString(bytes, 0, 5);
            Assert.AreEqual("%PDF-", cabecera);
        }

        [TestMethod]
        public void GenerarPdf_ReciboPago_DevuelvePdfValido()
        {
            ReciboPago recibo = new ReciboPago
            {
                Id = 1,
                Numero = "RP-00000001",
                FechaEmision = new DateTime(2026, 12, 16),
                Total = 15000m,
                MetodoPago = "Transferencia",
                EmpleadoId = 42,
                Empleado = new Empleado { Id = 42, Nombre = "Camila", Apellido = "Herrera" }
            };

            byte[] pdf = ExportadorPdfComprobante.GenerarPdf(recibo, CrearClienteEjemplo());
            AssertPdfValido(pdf);
        }

        [TestMethod]
        public void GenerarPdf_NotaVenta_DevuelvePdfValido()
        {
            NotaVenta notaVenta = new NotaVenta
            {
                Id = 2,
                Numero = "NV-00000001",
                FechaEmision = new DateTime(2026, 12, 1),
                Periodo = new DateTime(2026, 12, 1),
                Total = 15000m,
                CuotaClienteId = 1,
                CuotaCliente = new CuotaCliente
                {
                    Id = 1,
                    Cuota = new Cuota { Id = 1, Nombre = "Mensual", Precio = 15000m }
                }
            };

            byte[] pdf = ExportadorPdfComprobante.GenerarPdf(notaVenta, CrearClienteEjemplo());
            AssertPdfValido(pdf);
        }

        [TestMethod]
        public void GenerarPdf_NotaCredito_DevuelvePdfValido()
        {
            NotaCredito notaCredito = new NotaCredito
            {
                Id = 3,
                Numero = "NC-00000001",
                FechaEmision = new DateTime(2026, 12, 10),
                Total = 5000m,
                Motivo = "Bonificación por promoción mensual",
                NotaVentaId = 2,
                NotaVenta = new NotaVenta { Id = 2, Numero = "NV-00000001", Total = 15000m }
            };

            byte[] pdf = ExportadorPdfComprobante.GenerarPdf(notaCredito, CrearClienteEjemplo());
            AssertPdfValido(pdf);
        }

        [TestMethod]
        public void GenerarPdf_AjusteCuenta_DevuelvePdfValido()
        {
            AjusteCuenta ajuste = new AjusteCuenta
            {
                Id = 4,
                Numero = "AJ-00000001",
                FechaEmision = new DateTime(2026, 12, 15),
                Total = 2500m,
                Motivo = "Ajuste por diferencia de arancel",
                EmpleadoId = 51,
                Empleado = new Empleado { Id = 51, Nombre = "Bruno", Apellido = "Pignani" }
            };

            byte[] pdf = ExportadorPdfComprobante.GenerarPdf(ajuste, CrearClienteEjemplo());
            AssertPdfValido(pdf);
        }

        [TestMethod]
        public void GenerarPdf_ArgumentosNulos_LanzaArgumentNullException()
        {
            ReciboPago recibo = new ReciboPago { Numero = "RP-00000001", FechaEmision = DateTime.Today, Total = 1000m };
            Cliente cliente = CrearClienteEjemplo();

            Assert.ThrowsException<ArgumentNullException>(() => ExportadorPdfComprobante.GenerarPdf(null, cliente));
            Assert.ThrowsException<ArgumentNullException>(() => ExportadorPdfComprobante.GenerarPdf(recibo, null));
        }
    }
}
