using NUnit.Framework;
using OpenQA.Selenium;

namespace PeluqueriaCanina.Tests
{
    [TestFixture]
    public class HU10_CerrarSesionTests : MascotasBaseTest
    {
        [Test]
        public void HU10_CerrarSesion_CaminoFeliz()
        {
            IniciarSesionAdmin();
            Driver.FindElement(By.Id("btn-logout")).Click();
            EsperarHasta(() => Driver.Url.Contains("/Account/Login"));

            Assert.That(TextoDe(By.Id("titulo-login")), Is.EqualTo("Iniciar sesión"));
        }

        [Test]
        public void HU10_CerrarSesion_Negativa_AccesoSinSesion()
        {
            // Sin iniciar sesión, las páginas protegidas mandan al login
            IrA("/Duenos");

            Assert.That(Driver.Url, Does.Contain("/Account/Login"));
            Assert.That(TextoDe(By.Id("titulo-login")), Is.EqualTo("Iniciar sesión"));
        }
    }
}
