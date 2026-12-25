using System;
using System.Collections.Generic;

namespace Labb4Skola.Models;

public partial class Personal
{
    public int PersonalId { get; set; }

    public string Fornamn { get; set; } = null!;

    public string Efternamn { get; set; } = null!;

    public string Befattning { get; set; } = null!;

    public int? Avdelning { get; set; }

    public DateOnly? Anställningsdatum { get; set; }

    public decimal? Månadslön { get; set; }

    public virtual Avdelningar? AvdelningNavigation { get; set; }

    public virtual ICollection<ElevBetyg> ElevBetygs { get; set; } = new List<ElevBetyg>();

    public virtual ICollection<Klasser> Klassers { get; set; } = new List<Klasser>();
}
