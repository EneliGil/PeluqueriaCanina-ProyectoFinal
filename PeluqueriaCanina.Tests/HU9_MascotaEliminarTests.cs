using NUnit.Framework;
using OpenQA.Selenium;

namespace PeluqueriaCanina.Tests
{
    [TestFixture]
    public class HU9_MascotaEliminarTests : MascotasBaseTest
    {
        [SetUp]
        public void Login() => IniciarSesionAdmin();

        [Test]
        public void HU9_EliminarMascota_CaminoFeliz()
        {
            string nombre = NombreUnico();
            CrearMascota(nombre);

            Driver.FindElement(FilaMascota(nombre)).FindElement(By.CssSelector("a.btn-eliminar")).Click();
            Driver.FindElement(By.Id("confirmar-eliminar")).Click();

            Assert.That(TextoDe(By.Id("mensaje")), Is.EqualTo("Mascota eliminada correctamente."));
            Assert.That(Driver.FindElements(FilaMascota(nombre)).Count, Is.EqualTo(0));
        }

        [Test]
        public void HU9_EliminarMascota_Negativa_IdInexistente()
        {
            IrA("/Mascotas/Delete/2147483647");

            Assert.That(TextoDe(By.Id("no-encontrado")), Is.EqualTo("Registro no encontrado"));
        }
    }
}
