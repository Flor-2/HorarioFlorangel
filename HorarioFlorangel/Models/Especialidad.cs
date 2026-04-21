using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace HorarioFlorangel.Models;

public partial class Especialidad
{
    public long Id { get; set; }

    [Required(ErrorMessage = "Este campo es obligatorio")]
    public string? Nombre { get; set; }

    [JsonIgnore]
    public virtual ICollection<Asignatura> Asignaturas { get; set; } = new List<Asignatura>();
    
    [JsonIgnore]
    public virtual ICollection<Docente> IdDocentes { get; set; } = new List<Docente>();
}
