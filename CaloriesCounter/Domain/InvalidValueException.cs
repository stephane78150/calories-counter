namespace CaloriesCounter.Domain;

/// <summary>A value rejected by the domain rules. The message is shown on the page, in French, and nothing is saved.</summary>
public class InvalidValueException(string message) : Exception(message);
