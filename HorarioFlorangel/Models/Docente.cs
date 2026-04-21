using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace HorarioFlorangel.Models;

public partial class Docente
{
    public long Id { get; set; }

    [Required(ErrorMessage = "Este campo es obligatorio")]
    public string Nombre { get; set; } = null!;

    [Required(ErrorMessage = "Este campo es obligatorio")]
    public int HorasMax { get; set; }

    public virtual ICollection<Horario> Horarios { get; set; } = new List<Horario>();

    public virtual ICollection<Especialidad> IdEspecialidads { get; set; } = new List<Especialidad>();
}
