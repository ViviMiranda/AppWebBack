using System;
using System.Collections.Generic;

namespace TareasAPI.Models;

public partial class Tarea
{
    public int IdTarea { get; set; }
    public string? Nombre { get; set; }
    public DateOnly? Fecha { get; set; }
    public string Materia { get; set; }
}
