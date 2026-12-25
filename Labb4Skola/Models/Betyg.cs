using System;
using System.Collections.Generic;

namespace Labb4Skola.Models;

public partial class Betyg
{
    public int BetygId { get; set; }

    public string Betygsvarde { get; set; } = null!;

    public virtual ICollection<ElevBetyg> ElevBetygs { get; set; } = new List<ElevBetyg>();
}
