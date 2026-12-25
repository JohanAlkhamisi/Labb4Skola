using System;
using System.Collections.Generic;

namespace Labb4Skola.Models;

public partial class Avdelningar
{
    public int AvdelningId { get; set; }

    public string? Avdelningsnamn { get; set; }

    public virtual ICollection<Personal> Personals { get; set; } = new List<Personal>();
}
