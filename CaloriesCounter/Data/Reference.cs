using System.Text.Json;

namespace CaloriesCounter.Data;

/// <summary>Entrée de aliments.json. Valeurs pour 100 g (unite "g") ou par pièce (unite "piece").</summary>
public record Aliment(string Nom, string Unite, decimal Calories, decimal Proteines, decimal Glucides, decimal Lipides, decimal Fibres)
{
    public bool AuPoids => Unite == "g";

    public Consommation Consommer(DateOnly date, Repas repas, decimal quantite)
    {
        var facteur = AuPoids ? quantite / 100 : quantite;
        return new Consommation
        {
            Date = date,
            Repas = repas,
            Aliment = Nom,
            Unite = Unite,
            Quantite = quantite,
            Calories = Calories * facteur,
            Proteines = Proteines * facteur,
            Glucides = Glucides * facteur,
            Lipides = Lipides * facteur,
            Fibres = Fibres * facteur,
        };
    }
}

/// <summary>Contenu de activites_sportives.json.</summary>
public record BaremeSportif(decimal CaloriesPour60MinutesNatation, decimal CaloriesPour10000Pas)
{
    public decimal Depense(int minutesNatation, int pas) =>
        CaloriesPour60MinutesNatation * minutesNatation / 60 + CaloriesPour10000Pas * pas / 10000;
}

/// <summary>Lit les fichiers JSON à chaque appel : une modification est prise en compte en rechargeant la page.</summary>
public class Reference(IWebHostEnvironment environnement)
{
    public List<Aliment> Aliments()
    {
        var aliments = Lire<List<Aliment>>("aliments.json");
        var invalide = aliments.FirstOrDefault(a => string.IsNullOrWhiteSpace(a.Nom) || a.Unite is not ("g" or "piece"));
        if (invalide is not null)
            throw new InvalidDataException($"aliments.json : « {invalide.Nom} » doit avoir un nom et une unite \"g\" ou \"piece\".");
        return aliments.OrderBy(a => a.Nom, StringComparer.CurrentCultureIgnoreCase).ToList();
    }

    public BaremeSportif Bareme() => Lire<BaremeSportif>("activites_sportives.json");

    private T Lire<T>(string fichier)
    {
        var chemin = Path.Combine(environnement.ContentRootPath, fichier);
        try
        {
            return JsonSerializer.Deserialize<T>(File.ReadAllText(chemin), JsonSerializerOptions.Web)
                ?? throw new InvalidDataException($"{fichier} est vide.");
        }
        catch (JsonException e)
        {
            throw new InvalidDataException($"{fichier} est mal formé (ligne {e.LineNumber + 1}).", e);
        }
    }
}
