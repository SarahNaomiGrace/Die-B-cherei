namespace DieBuecherei;

public class Medium
{
    public int Id { get; set; }
    public string Titel { get; set; } = "";
    public bool IstVerliehen { get; set; }
    public DateTime? Ausleihdatum { get; set; }
    public DateTime? Rueckgabedatum { get; set; }

    // TODO: prüft Verleihbarkeit / Fristüberschreitung
    public virtual bool PruefenObVerleihbar() { return false; }

    // TODO: Ausleihen-Logik
    public virtual void Ausleihen(Kunde kunde) { }

    // TODO: Rücknahme-Logik
    public virtual void Ruecknahme() { }
}


