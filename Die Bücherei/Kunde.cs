using System;
using System.Collections.Generic;

namespace DieBuecherei
{
    public class Kunde : Person
    {
        public List<Medium> AusgelieheneMedien { get; } = new List<Medium>();
    }
}
