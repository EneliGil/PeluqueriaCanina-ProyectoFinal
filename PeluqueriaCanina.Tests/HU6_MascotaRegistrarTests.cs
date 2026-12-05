using NUnit.Framework;
using OpenQA.Selenium;

namespace PeluqueriaCanina.Tests
{
    [TestFixture]
    public class HU6_MascotaRegistrarTests : MascotasBaseTest
    {
        [SetUp]
        public void Login() => IniciarSesionAdmin();

        [Test]
        public void HU6_RegistrarMascota_CaminoFeliz()
        {
            string nombre = NombreUnico();
            CrearMascota(nombre, "Labrador", "25.5", "2020-05-10");

            Assert.That(TextoDe(By.Id("mensaje")), Is.EqualTo("Mascota registrada correctamente."));
            Assert.That(Driver.FindElements(FilaMascota(nombre)).Count, Is.EqualTo(1));
        }

        [Test]
        public void HU6_RegistrarMascota_Negativa_NombreVacio()
        {
            CrearMascota("");

            Assert.That(ErrorDeCampo("Nombre"), Is.EqualTo("El nombre es obligatorio."));
            Assert.That(Driver.Url, Does.Contain("/Mascotas/Create"));
        }
    }
}
