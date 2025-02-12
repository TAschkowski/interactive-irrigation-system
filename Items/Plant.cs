#nullable enable
/// <summary>
/// A class that represents a real plant
/// with moisture, temperature and lighting attributes.
/// </summary>
public class Plant : Item
{
	public Attribute? Moisture { get; set; }
	public Attribute? Temperature { get; set; }
	public Attribute? Lighting { get; set; }

	// * Added by Tom's request
	// If no attribute/device was specified, returns -1
	public int PumpActPin { get { return this.Moisture?.Actor?.Port ?? -1; } }
	public int PumpSenPin { get { return this.Moisture?.Sensor?.Port ?? -1; } }
    public int TempActPin { get { return this.Temperature?.Actor?.Port ?? -1; } }
    public int TempSenPin { get { return this.Temperature?.Sensor?.Port ?? -1; } }
    public int LightActPin { get { return this.Lighting?.Actor?.Port ?? -1; } }
    public int LightSenPin { get { return this.Lighting?.Sensor?.Port ?? -1; } }

    /// <summary>
    /// An ItemState[] of all states this object is allowed to have.
    /// </summary>
    public override ItemState[] AllowedStates
    {
        get
        {
            return new ItemState[4]
            {
                ItemState.Dead,
                ItemState.Sick,
                ItemState.Ok,
                ItemState.Good
            };
        }
    }

    /// <summary>
    /// Creates a new Plant.
    /// </summary>
    /// <param name="name">A name this plant is identified by.</param>
    /// <param name="id">An id of this plant. Used for deserializing.</param>
    public Plant(string name = "No-name plant", int? id = null) : base(name.Length, id)
	{
        this.Name = name;
		this.State = ItemState.Dead;
	}

	/// <summary>
	/// Checks if given <paramref name="obj"/> has same basic properties
	/// (excluding ids) and same attributes.
	/// </summary>
	/// <param name="obj">The object to compare this instance to.</param>
	/// <returns>True if <paramref name="obj"/> is a Plant and
	/// it has same properties. False otherwise or
	/// if <paramref name="obj"/> is null.</returns>
	public override bool Equals(object? obj)
	{
		if (obj is null) return false;
		if (!(obj is Plant)) return false;

		Plant comparedPlant = obj as Plant;
		if (!base.Equals(comparedPlant)) return false;

        // Equals operations with nullable types:
        // 1) null.Equals(not null) -> null
        // 2) null.Equals(null)		-> true
        // 3) not null.Equals(null) -> false

        // The comparison is applied to every attribute pair as follows:
        // 1) Is attribute of this instance null ?? yes -> (1.1) : no -> (2)
        // 1.1) Is attribute of the other instance null ? yes -> true : no -> false
        // 2) Is the other attribute null ? yes -> false : no -> (2.1)
        // 2.1) Are both attributes equal ? yes -> true : no -> false
        bool hasSameMoisture = this.Moisture?.Equals(comparedPlant.Moisture) ??
            comparedPlant.Moisture is null;
		bool hasSameTemperature = this.Temperature?.Equals(comparedPlant.Temperature) ??
			comparedPlant.Temperature is null;
        bool hasSameLighting = this.Lighting?.Equals(comparedPlant.Lighting) ??
			comparedPlant.Lighting is null;

		return hasSameMoisture && hasSameTemperature && hasSameLighting;
    }
    // VS wanted me so badly (⌐■_■) to override this method
    // because of overwritten Equals()
    public override int GetHashCode() { return base.GetHashCode(); }

    public override string ToString()
    {
		string moistureText = this.Moisture is null ?
				"undefined" : this.Moisture.ToString();
		string temperatureText = this.Temperature is null ?
				"undefined" : this.Temperature.ToString();
		string lightingText = this.Lighting is null ?
				"undefined" : this.Lighting.ToString();

        string plantLine = $"[Plant]\n" +
            $"{base.ToString()}\n" +
            $"[Moisture]\n{moistureText}\n" +
            $"[Temperature]\n{temperatureText}\n" +
            $"[Lighting]\n{lightingText}";

        return plantLine;
    }
}