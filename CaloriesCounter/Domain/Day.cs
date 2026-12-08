namespace CaloriesCounter.Domain;

/// <summary>
/// Aggregate root for one date: its activity and hunger note. It enforces its own rules;
/// callers change it only through its methods.
/// </summary>
public class Day
{
    public const int MaxHungerNoteLength = 1000;

    // Used by EF Core, which then sets each property.
    private Day() { }

    public Day(DateOnly date)
    {
        Date = date;
    }

    public DateOnly Date { get; private set; }
    public Activity Activity { get; private set; } = Activity.None;
    public decimal ExerciseExpenditure { get; private set; }
    public string HungerNote { get; private set; } = "";

    /// <summary>Sets the activity and its expenditure together, so they never disagree.</summary>
    public void RecordActivity(Activity activity, decimal exerciseExpenditure)
    {
        Activity = activity;
        ExerciseExpenditure = exerciseExpenditure;
    }

    public void RecordHungerNote(string note)
    {
        if (note.Length > MaxHungerNoteLength)
            throw new InvalidValueException($"La note de faim ne peut pas dépasser {MaxHungerNoteLength} caractères.");

        HungerNote = note;
    }
}
