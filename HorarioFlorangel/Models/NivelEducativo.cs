using System;
using System.Collections.Generic;

namespace HorarioFlorangel.Models;

public partial class NivelEducativo
{
    public long Id { get; set; }

    public string? Nombre { get; set; }

    public virtual ICollection<Grupo> Grupos { get; set; } = new List<Grupo>();

    public virtual ICollection<Horario> Horarios { get; set; } = new List<Horario>();
}
