using System;
using System.Collections.Generic;

namespace HorarioFlorangel.Models;

public partial class DiasSemanale
{
    public long Id { get; set; }

    public string Nombre { get; set; } = null!;

    public virtual ICollection<Horario> Horarios { get; set; } = new List<Horario>();
}
