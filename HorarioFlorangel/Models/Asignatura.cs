using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json.Serialization;

namespace HorarioFlorangel.Models;

public partial class Asignatura
{
    public long Id { get; set; }

    [Required(ErrorMessage = "El codigo es obligatorio")]
    [NotNull]
    public string? Codigo { get; set; }

    [Required(ErrorMessage = "El nombre es obligatorio")]
    [NotNull]
    public string Nombre { get; set; } = null!;

    [Required(ErrorMessage = "Los creditos obligatorio")]
    [Range(1, 6, ErrorMessage ="El rango de creditos es 1 al 6")]
    public int HorasSemanales { get; set; }

    [Required(ErrorMessage = "La especialidad es obligatoria")]
    [NotNull]
    public long IdEspecialidad { get; set; }

    [JsonIgnore]
    public virtual ICollection<Horario> Horarios { get; set; } = new List<Horario>();

    [JsonIgnore]
    public virtual Especialidad IdEspecialidadNavigation { get; set; } = null!;
}
