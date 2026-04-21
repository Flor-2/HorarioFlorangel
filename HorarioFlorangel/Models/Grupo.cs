using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace HorarioFlorangel.Models;

public partial class Grupo
{
    [Key]
    public long Id { get; set; }

    [Required(ErrorMessage = "Este campo es obligatorio")]
    public string Nombre { get; set; } = null!;

    [Required(ErrorMessage = "Este campo es obligatorio")]
    public long IdNivelEducativo { get; set; }

    public virtual NivelEducativo IdNivelEducativoNavigation { get; set; } = null!;
}
