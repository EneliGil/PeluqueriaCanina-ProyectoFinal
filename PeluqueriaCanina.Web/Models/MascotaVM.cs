using System.ComponentModel.DataAnnotations;

namespace PeluqueriaCanina.Web.Models
{
    public class MascotaVM
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "El nombre es obligatorio.")]
        [StringLength(100, ErrorMessage = "El nombre no puede exceder 100 caracteres.")]
        public string Nombre { get; set; } = "";

        [Required(ErrorMessage = "La raza es obligatoria.")]
        [StringLength(100, ErrorMessage = "La raza no puede exceder 100 caracteres.")]
        public string Raza { get; set; } = "";

        [Required(ErrorMessage = "El peso es obligatorio.")]
        [Range(0.1, 200, ErrorMessage = "El peso debe estar entre 0.1 y 200 kg.")]
        [Display(Name = "Peso (kg)")]
        public decimal? Peso { get; set; }

        [Required(ErrorMessage = "La fecha de nacimiento es obligatoria.")]
        [Display(Name = "Fecha de nacimiento")]
        public DateTime? FechaNacimiento { get; set; }

        [Required(ErrorMessage = "Debe seleccionar un dueño.")]
        [Display(Name = "Dueño")]
        public int? DuenoID { get; set; }
    }
}
