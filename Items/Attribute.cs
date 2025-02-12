#nullable enable
/// <summary>
/// A class that summarize information about single
/// attribute of a plant (moisture/temperature/lighting).
/// </summary>
public class Attribute
{
	public Sensor? Sensor { get; set; }
	public Actor? Actor { get; set; }
	public float?[] Range = new float?[2];

	public readonly AttributeType Type;

	public Attribute(Sensor? sensor, Actor? actor, float?[] range, AttributeType type)
    {
		this.Sensor = sensor;
        this.Actor = actor;
		this.Range = range;
		this.Type = type;
    }

    /// <summary>
    /// Checks if given <paramref name="obj"/> has same range, Sensor and Actor.
    /// </summary>
    /// <param name="obj">The object to compare this instance to.</param>
    /// <returns>True if <paramref name="obj"/> is an Attribute and
    /// it has same properties. False otherwise or
    /// if <paramref name="obj"/> is null.</returns>
    public override bool Equals(object? obj)
	{
		if (obj is null) return false;
		if (!(obj is Attribute)) return false;

		Attribute compareAttribute = obj as Attribute;

		// Default value for ranges: [null, null]
		bool hasSameRange = this.Range[0] == compareAttribute.Range[0] &&
							this.Range[1] == compareAttribute.Range[1];

		// Equals operations with nullable types:
		// 1) null.Equals(not null) -> null
		// 2) null.Equals(null)		-> true
		// 3) not null.Equals(null) -> false

        // The comparison is applied to every device pair as follows:
        // 1) Is device of this instance null ?? yes -> (1.1) : no -> (2)
		// 1.1) Is device of the other instance null ? yes -> true : no -> false
		// 2) Is the other device null ? yes -> false : no -> (2.1)
		// 2.1) Are both devices equal ? yes -> true : no -> false
        bool hasSameSensor= this.Sensor?.Equals(compareAttribute.Sensor) ??
			compareAttribute.Sensor is null;
		bool hasSameActor= this.Actor?.Equals(compareAttribute.Actor) ??
			compareAttribute.Actor is null;

		return hasSameRange && hasSameSensor&& hasSameActor;
	}
    // VS wanted me so badly (⌐■_■) to override this method
    // because of overwritten Equals()
    public override int GetHashCode() { return base.GetHashCode(); }

    public override string ToString()
	{
        string sensorLine = this.Sensor is null ?
            "unassigned" : $"{this.Sensor.Name}/{this.Sensor.Id}/{this.Sensor.Port}";
        string actorLine = this.Actor is null ?
            "unassigned" : $"{this.Actor.Name}/{this.Actor.Id}/{this.Actor.Port}";
        string rangeLine = $"[{this.Range[0] ?? 0}, {this.Range[1] ?? 0}]";

		string attributeLine = $"	[Sensor]\n" +
			$"	{sensorLine}\n" +
			$"	[Actor]\n" +
			$"	{actorLine}\n" +
			$"	[Range]\n" +
			$"	{rangeLine}";

        return attributeLine;
	}
}
public enum AttributeType
{
	None,
	Moisture,
	Temperature,
	Lighting
}