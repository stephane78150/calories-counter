namespace CaloriesCounter.Data;

public enum Repas { PetitDejeuner, Dejeuner, Diner, Collation }

/// <summary>Quantité d'un aliment prise à un repas. Les valeurs nutritionnelles sont copiées à la saisie.</summary>
public class Consommation
{
    public int Id { get; set; }
    public DateOnly Date { get; set; }
    public Repas Repas { get; set; }
    public string Aliment { get; set; } = "";
    public string Unite { get; set; } = "";
    public decimal Quantite { get; set; }
    public decimal Calories { get; set; }
    public decimal Proteines { get; set; }
    public decimal Glucides { get; set; }
    public decimal Lipides { get; set; }
    public decimal Fibres { get; set; }
}

/// <summary>Activité et note de faim d'une date.</summary>
public class Journee
{
    public DateOnly Date { get; set; }
    public int MinutesNatation { get; set; }
    public int Pas { get; set; }
    public decimal DepenseSportive { get; set; }
    public string NoteFaim { get; set; } = "";
}
