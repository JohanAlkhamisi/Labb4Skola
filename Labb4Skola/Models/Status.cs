using System;
using System.Collections.Generic;

namespace Labb4Skola.Models;

public partial class Status
{
    public int StatusId { get; set; }

    public string? Statusnamn { get; set; }

    public string? Statustyp { get; set; }

    public virtual ICollection<Kurser> Kursers { get; set; } = new List<Kurser>();

    public virtual ICollection<Kursregistreringar> Kursregistreringars { get; set; } = new List<Kursregistreringar>();
}
