using System;
using System.ComponentModel.DataAnnotations;

namespace ControlEventosMVC_2948012023.Models
{
    public class Evento
    {
        [Key]
        [Required]
        [Display(Name = "Carné")]
        [StringLength(50)]
        public string Carne { get; set; }

        [Required]
        [StringLength(200)]
        [Display(Name = "Nombre del Participante")]
        public string Nombre { get; set; }

        [Required]
        [DataType(DataType.Date)]
        [Display(Name = "Fecha del Evento")]
        public DateTime Fecha { get; set; }

        [Required]
        [StringLength(200)]
        [Display(Name = "Lugar")]
        public string Lugar { get; set; }

        [Required]
        [EmailAddress]
        [Display(Name = "Correo Electrónico")]
        public string Email { get; set; }
    }
}
