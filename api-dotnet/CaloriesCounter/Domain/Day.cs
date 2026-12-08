namespace CaloriesCounter.Domain;

/// <summary>
/// Aggregate root for one date: its intakes, activity and hunger note. It enforces its own rules;
/// callers change it only through its methods.
/// </summary>
public class Day
{
    public const int MaxHungerNoteLength = 1000;

    private readonly List<Intake> _intakes = [];
    private readonly List<int> _removedIntakeIds = [];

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
    public IReadOnlyList<Intake> Intakes => _intakes;

    /// <summary>Ids of the stored intakes taken out of this day, so saving deletes exactly those rows.</summary>
    public IReadOnlyList<int> RemovedIntakeIds => _removedIntakeIds;

    /// <summary>Calories, protein, carbs, fat and fiber of the intakes taken at a meal.</summary>
    public NutritionalValues TotalFor(Meal meal) =>
        _intakes.Where(i => i.Meal == meal).Aggregate(NutritionalValues.Zero, (total, i) => total.Add(i.Values));

    /// <summary>Calories, protein, carbs, fat and fiber of all the intakes of the day.</summary>
    public NutritionalValues Total =>
        _intakes.Aggregate(NutritionalValues.Zero, (total, i) => total.Add(i.Values));

    /// <summary>Whether the day has anything recorded. A day with nothing recorded does not appear in History.</summary>
    public bool IsRecorded =>
        _intakes.Count > 0 || Activity.SwimmingMinutes > 0 || Activity.Steps > 0 || HungerNote != "";

    public void AddIntake(Intake intake) => _intakes.Add(intake);

    public void RemoveIntake(int intakeId)
    {
        if (intakeId != 0 && _intakes.Any(i => i.Id == intakeId))
            _removedIntakeIds.Add(intakeId);
        _intakes.RemoveAll(i => i.Id == intakeId);
    }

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
