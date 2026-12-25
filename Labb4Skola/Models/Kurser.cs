using System;
using System.Collections.Generic;

namespace Labb4Skola.Models;

public partial class Kurser
{
    public int KursId { get; set; }

    public string Kursnamn { get; set; } = null!;

    public int Kursstatus { get; set; }

    public virtual ICollection<ElevBetyg> ElevBetygs { get; set; } = new List<ElevBetyg>();

    public virtual ICollection<Kursregistreringar> Kursregistreringars { get; set; } = new List<Kursregistreringar>();

    public virtual Status KursstatusNavigation { get; set; } = null!;
}
