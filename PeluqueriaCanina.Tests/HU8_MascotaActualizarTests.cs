using NUnit.Framework;
using OpenQA.Selenium;

namespace PeluqueriaCanina.Tests
{
    [TestFixture]
    public class HU8_MascotaActualizarTests : MascotasBaseTest
    {
        private string _nombre = "";

        [SetUp]
        public void PrepararMascota()
        {
            IniciarSesionAdmin();
            _nombre = NombreUnico();
            CrearMascota(_nombre, "Mestizo");
            Driver.FindElement(FilaMascota(_nombre)).FindElement(By.CssSelector("a.btn-editar")).Click();
        }

        [Test]
        public void HU8_ActualizarMascota_CaminoFeliz()
        {
            LlenarCampo("Raza", "Poodle");
            Driver.FindElement(By.Id("guardar")).Click();

            Assert.That(TextoDe(By.Id("mensaje")), Is.EqualTo("Mascota actualizada correctamente."));
            Assert.That(Driver.FindElement(FilaMascota(_nombre)).Text, Does.Contain("Poodle"));
        }

        [Test]
        public void HU8_ActualizarMascota_Negativa_RazaVacia()
        {
            LlenarCampo("Raza", "");
            Driver.FindElement(By.Id("guardar")).Click();

            Assert.That(ErrorDeCampo("Raza"), Is.EqualTo("La raza es obligatoria."));
        }
    }
}
