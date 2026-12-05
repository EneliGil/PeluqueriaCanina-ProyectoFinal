using OpenQA.Selenium;

namespace PeluqueriaCanina.Tests
{
    // Métodos reutilizables para las pruebas de Mascotas (usa el BaseTest que ya tienes)
    public abstract class MascotasBaseTest : BaseTest
    {
        // Dueño que crea el script SQL
        protected const string DuenoSemilla = "Cliente Con Mascota";

        protected By FilaMascota(string nombre) =>
            By.XPath($"//table[@id='tabla-mascotas']//tr[td[normalize-space(.)='{nombre}']]");

        protected void EsperarHasta(Func<bool> condicion, int segundos = 10)
        {
            var fin = DateTime.Now.AddSeconds(segundos);
            while (DateTime.Now < fin)
            {
                try { if (condicion()) return; } catch (WebDriverException) { }
                Thread.Sleep(200);
            }
        }

        protected void CrearMascota(string nombre, string raza = "Mestizo", string peso = "12.5", string fecha = "2021-03-15")
        {
            IrA("/Mascotas/Create");
            LlenarCampo("Nombre", nombre);
            LlenarCampo("Raza", raza);
            LlenarCampo("Peso", peso);
            LlenarCampo("FechaNacimiento", fecha);
            Driver.FindElement(By.Id("DuenoID")).SendKeys(DuenoSemilla);
            Driver.FindElement(By.Id("guardar")).Click();

            // Esperar a que guarde (vuelve a la lista) o muestre errores de validación
            EsperarHasta(() => !Driver.Url.Contains("/Mascotas/Create")
                               || Driver.PageSource.Contains("field-validation-error"));
        }
    }
}
