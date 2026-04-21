using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace HorarioFlorangel.Models;

public partial class Aula
{
    public long Id { get; set; }

    [Required(ErrorMessage = "Este campo es obligatorio")]
    public string Nombre { get; set; } = null!;

    [Required(ErrorMessage = "Este campo es obligatorio")]
    [Range(1,1000,ErrorMessage = "El rango de capacidad es 1 a 1000")]
    public int Capacidad { get; set; }

    public virtual ICollection<Horario> Horarios { get; set; } = new List<Horario>();
}
