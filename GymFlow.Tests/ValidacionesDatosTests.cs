using GymFlow.Aplicacion;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System.Globalization;

namespace GymFlow.Tests
{
    [TestClass]
    public class ValidacionesDatosTests
    {
        [TestMethod]
        public void NormalizarTexto_RecortaYColapsaEspaciosMultiples()
        {
            Assert.AreEqual(string.Empty, ValidacionesDatos.NormalizarTexto(null));
            Assert.AreEqual(string.Empty, ValidacionesDatos.NormalizarTexto("   "));
            Assert.AreEqual("Juan Carlos Pérez", ValidacionesDatos.NormalizarTexto("  Juan   Carlos\t  Pérez  "));
        }

        [TestMethod]
        public void TryParseDni_AplicaTrimYRechazaEspaciosInternosPuntosYLongitudesFueraDeRango()
        {
            int dni;

            Assert.IsTrue(ValidacionesDatos.TryParseDni("  30111222  ", out dni));
            Assert.AreEqual(30111222, dni);
            Assert.IsFalse(ValidacionesDatos.TryParseDni("30 111222", out dni));
            Assert.IsFalse(ValidacionesDatos.TryParseDni("30.111.222", out dni));
            Assert.IsFalse(ValidacionesDatos.TryParseDni("301122", out dni));
            Assert.IsFalse(ValidacionesDatos.TryParseDni("301112222", out dni));
            Assert.IsFalse(ValidacionesDatos.TryParseDni("3011122A", out dni));
        }

        [TestMethod]
        public void TryParseDni_AceptaSieteYOchoDigitos()
        {
            int dni;

            Assert.IsTrue(ValidacionesDatos.TryParseDni("1234567", out dni));
            Assert.AreEqual(1234567, dni);
            Assert.IsTrue(ValidacionesDatos.TryParseDni("30111222", out dni));
            Assert.AreEqual(30111222, dni);
        }

        [TestMethod]
        public void EsNombreValido_AceptaLetrasConTildesYRechazaNumerosYSimbolos()
        {
            Assert.IsTrue(ValidacionesDatos.EsNombreValido("María José"));
            Assert.IsTrue(ValidacionesDatos.EsNombreValido("  Núñez   O'Connor  "));
            Assert.IsTrue(ValidacionesDatos.EsNombreValido("Pérez-Gómez"));
            Assert.IsFalse(ValidacionesDatos.EsNombreValido(""));
            Assert.IsFalse(ValidacionesDatos.EsNombreValido("   "));
            Assert.IsFalse(ValidacionesDatos.EsNombreValido("Juan123"));
            Assert.IsFalse(ValidacionesDatos.EsNombreValido("Ana@Gym"));
            Assert.IsFalse(ValidacionesDatos.EsNombreValido("12345"));
        }

        [TestMethod]
        public void EsTelefonoValido_AceptaFormatoHabitualYRechazaValoresInvalidos()
        {
            Assert.IsFalse(ValidacionesDatos.EsTelefonoValido(""));
            Assert.IsTrue(ValidacionesDatos.EsTelefonoValido("+54 11 5555-5555"));
            Assert.IsTrue(ValidacionesDatos.EsTelefonoValido("3415093520"));
            Assert.IsFalse(ValidacionesDatos.EsTelefonoValido("123456"));
            Assert.IsFalse(ValidacionesDatos.EsTelefonoValido("12ABC345"));
            Assert.IsFalse(ValidacionesDatos.EsTelefonoValido("341-555@123"));
        }

        [TestMethod]
        public void TryParseImportePositivo_AceptaPositivosYRechazaNegativosCeroYParentesis()
        {
            CultureInfo ar = CultureInfo.GetCultureInfo("es-AR");
            decimal importe;

            Assert.IsTrue(ValidacionesDatos.TryParseImportePositivo("15000,50", out importe, ar));
            Assert.AreEqual(15000.50m, importe);
            Assert.IsFalse(ValidacionesDatos.TryParseImportePositivo("0", out importe, ar));
            Assert.IsFalse(ValidacionesDatos.TryParseImportePositivo("-100", out importe, ar));
            Assert.IsFalse(ValidacionesDatos.TryParseImportePositivo("(100)", out importe, ar));
            Assert.IsFalse(ValidacionesDatos.TryParseImportePositivo("+100", out importe, ar));
            Assert.IsFalse(ValidacionesDatos.TryParseImportePositivo("abc", out importe, ar));
        }
    }
}
