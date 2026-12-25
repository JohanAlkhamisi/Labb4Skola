using System;
using System.Collections.Generic;

namespace Labb4Skola.Models;

public partial class Klasser
{
    public int KlassId { get; set; }

    public string Klassnamn { get; set; } = null!;

    public int AnsvarigLarareId { get; set; }

    public virtual Personal AnsvarigLarare { get; set; } = null!;

    public virtual ICollection<Elever> Elevers { get; set; } = new List<Elever>();
}
