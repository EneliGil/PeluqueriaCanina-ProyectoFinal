using NUnit.Framework;
using OpenQA.Selenium;

namespace PeluqueriaCanina.Tests
{
    [TestFixture]
    public class HU7_MascotaListarTests : MascotasBaseTest
    {
        [SetUp]
        public void Login()
        {
            IniciarSesionAdmin();
            IrA("/Mascotas");
        }

        [Test]
        public void HU7_ListarMascotas_CaminoFeliz()
        {
            // "Rex" viene del script SQL
            Assert.That(Driver.FindElements(FilaMascota("Rex")).Count, Is.GreaterThanOrEqualTo(1));
        }

        [Test]
        public void HU7_ListarMascotas_Negativa_BusquedaSinResultados()
        {
            LlenarCampo("q", "ZZZ_no_existe_999");
            Driver.FindElement(By.Id("buscar")).Click();

            Assert.That(TextoDe(By.Id("sin-resultados")), Is.EqualTo("No se encontraron mascotas."));
        }
    }
}
