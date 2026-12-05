using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using PeluqueriaCanina.BLL.Modelos;
using PeluqueriaCanina.DAL;
using PeluqueriaCanina.Web.Models;

namespace PeluqueriaCanina.Web.Controllers
{
    [Authorize]
    public class MascotasController : Controller
    {
        private readonly MascotaRepository _repo = new MascotaRepository();
        private readonly DuenoRepository _duenos = new DuenoRepository();

        private void CargarDuenos(int? seleccionado = null)
        {
            ViewBag.Duenos = new SelectList(_duenos.ObtenerTodos(), "Id", "NombreCompleto", seleccionado);
        }

        private void ValidarExtra(MascotaVM vm)
        {
            if (vm.FechaNacimiento.HasValue && vm.FechaNacimiento.Value.Date > DateTime.Today)
                ModelState.AddModelError("FechaNacimiento", "La fecha de nacimiento no puede ser futura.");
        }

        // READ (con búsqueda)
        public IActionResult Index(string? q)
        {
            var lista = _repo.ObtenerTodos();
            q = q?.Trim();
            if (!string.IsNullOrEmpty(q))
            {
                lista = lista.Where(m =>
                    m.Nombre.Contains(q, StringComparison.OrdinalIgnoreCase) ||
                    m.Raza.Contains(q, StringComparison.OrdinalIgnoreCase)).ToList();
            }
            ViewBag.Q = q;
            return View(lista);
        }

        // CREATE
        [HttpGet]
        public IActionResult Create()
        {
            CargarDuenos();
            return View(new MascotaVM());
        }

        [HttpPost]
        public IActionResult Create(MascotaVM vm)
        {
            ValidarExtra(vm);
            if (!ModelState.IsValid)
            {
                CargarDuenos(vm.DuenoID);
                return View(vm);
            }

            var nueva = new Mascota
            {
                Id = 0,
                Nombre = vm.Nombre.Trim(),
                Raza = vm.Raza.Trim(),
                Peso = vm.Peso!.Value,
                FechaNacimiento = vm.FechaNacimiento!.Value,
                DuenoID = vm.DuenoID!.Value
            };

            if (_repo.Agregar(nueva))
            {
                TempData["Mensaje"] = "Mascota registrada correctamente.";
                return RedirectToAction(nameof(Index));
            }

            ModelState.AddModelError("", "No se pudo guardar la mascota.");
            CargarDuenos(vm.DuenoID);
            return View(vm);
        }

        // UPDATE
        [HttpGet]
        public IActionResult Edit(int id)
        {
            var m = _repo.ObtenerPorId(id);
            if (m == null) return NoEncontrado();

            CargarDuenos(m.DuenoID);
            return View(new MascotaVM
            {
                Id = m.Id,
                Nombre = m.Nombre,
                Raza = m.Raza,
                Peso = m.Peso,
                FechaNacimiento = m.FechaNacimiento,
                DuenoID = m.DuenoID
            });
        }

        [HttpPost]
        public IActionResult Edit(MascotaVM vm)
        {
            ValidarExtra(vm);
            if (!ModelState.IsValid)
            {
                CargarDuenos(vm.DuenoID);
                return View(vm);
            }

            var actualizada = new Mascota
            {
                Id = vm.Id,
                Nombre = vm.Nombre.Trim(),
                Raza = vm.Raza.Trim(),
                Peso = vm.Peso!.Value,
                FechaNacimiento = vm.FechaNacimiento!.Value,
                DuenoID = vm.DuenoID!.Value
            };

            if (_repo.Actualizar(actualizada))
            {
                TempData["Mensaje"] = "Mascota actualizada correctamente.";
                return RedirectToAction(nameof(Index));
            }

            ModelState.AddModelError("", "No se pudo actualizar la mascota.");
            CargarDuenos(vm.DuenoID);
            return View(vm);
        }

        // DELETE
        [HttpGet]
        public IActionResult Delete(int id)
        {
            var m = _repo.ObtenerPorId(id);
            if (m == null) return NoEncontrado();
            return View(m);
        }

        [HttpPost]
        public IActionResult DeleteConfirmed(int id)
        {
            if (_repo.ObtenerPorId(id) == null) return NoEncontrado();

            if (_repo.Eliminar(id))
                TempData["Mensaje"] = "Mascota eliminada correctamente.";
            else
                TempData["Error"] = "No se puede eliminar: la mascota tiene citas registradas.";

            return RedirectToAction(nameof(Index));
        }

        private IActionResult NoEncontrado()
        {
            Response.StatusCode = 404;
            return View("NoEncontrado");
        }
    }
}
