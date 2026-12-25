using System;
using System.Collections.Generic;

namespace Labb4Skola.Models;

public partial class Elever
{
    public int ElevId { get; set; }

    public string Fornamn { get; set; } = null!;

    public string Efternamn { get; set; } = null!;

    public string Personnummer { get; set; } = null!;

    public int KlassId { get; set; }

    public virtual ICollection<ElevBetyg> ElevBetygs { get; set; } = new List<ElevBetyg>();

    public virtual Klasser Klass { get; set; } = null!;

    public virtual ICollection<Kursregistreringar> Kursregistreringars { get; set; } = new List<Kursregistreringar>();
}
