using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace HorarioFlorangel.Models;

public partial class Horario
{
    public long Id { get; set; }

    [Required(ErrorMessage = "Este campo es obligatorio")]
    public long Periodo { get; set; }

    [Required(ErrorMessage = "Este campo es obligatorio")]
    public long Año { get; set; }

    [Required(ErrorMessage = "Este campo es obligatorio")]
    public TimeOnly HoraInicio { get; set; }

    [Required(ErrorMessage = "Este campo es obligatorio")]
    public TimeOnly HoraFin { get; set; }

    [Required(ErrorMessage = "Este campo es obligatorio")]
    public int? HorasAsignadas { get; set; }

    [Required(ErrorMessage = "Este campo es obligatorio")]
    public long IdDiaSemanales { get; set; }

    [Required(ErrorMessage = "Este campo es obligatorio")]
    public long IdNivelEducativo { get; set; }

    [Required(ErrorMessage = "Este campo es obligatorio")]
    public long IdAsignatura { get; set; }

    [Required(ErrorMessage = "Este campo es obligatorio")]
    public long IdDocente { get; set; }

    [Required(ErrorMessage = "Este campo es obligatorio")]
    public long IdGrupo { get; set; }

    [Required(ErrorMessage = "Este campo es obligatorio")]
    public long IdAula { get; set; }

    public virtual Asignatura IdAsignaturaNavigation { get; set; } = null!;

    public virtual Aula IdAulaNavigation { get; set; } = null!;

    public virtual DiasSemanale IdDiaSemanalesNavigation { get; set; } = null!;

    public virtual Docente IdDocenteNavigation { get; set; } = null!;

    public virtual NivelEducativo IdNivelEducativoNavigation { get; set; } = null!;
}
