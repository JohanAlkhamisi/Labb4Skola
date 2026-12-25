using System;
using System.Collections.Generic;

namespace Labb4Skola.Models;

public partial class Kursregistreringar
{
    public int KursregistreringarId { get; set; }

    public int ElevId { get; set; }

    public int KursId { get; set; }

    public int Registreringsstatus { get; set; }

    public virtual Elever Elev { get; set; } = null!;

    public virtual Kurser Kurs { get; set; } = null!;

    public virtual Status RegistreringsstatusNavigation { get; set; } = null!;
}
