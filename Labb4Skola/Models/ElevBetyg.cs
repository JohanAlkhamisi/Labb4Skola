using System;
using System.Collections.Generic;

namespace Labb4Skola.Models;

public partial class ElevBetyg
{
    public int ElevBetygId { get; set; }

    public int ElevId { get; set; }

    public int KursId { get; set; }

    public int LarareId { get; set; }

    public int BetygId { get; set; }

    public DateOnly Betygsdatum { get; set; }

    public virtual Betyg Betyg { get; set; } = null!;

    public virtual Elever Elev { get; set; } = null!;

    public virtual Kurser Kurs { get; set; } = null!;

    public virtual Personal Larare { get; set; } = null!;
}
