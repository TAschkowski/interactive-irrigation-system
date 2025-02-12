#nullable enable
/// <summary>
/// A class that represents
/// a real moisture-, temperature-
/// or lighting sensor.
/// </summary>
public class Sensor : Item
{
    public int Port { get; set; }
    public Measurement LastMeasurement { get; set; }

    /// <summary>
    /// An ItemState[] of all states this object is allowed to have.
    /// </summary>
    public override ItemState[] AllowedStates
    {
        get
        {
            return new ItemState[2]
            {
                ItemState.Off,
                ItemState.On
            };
        }
    }

    /// <summary>
    /// Creates a new Sensor.
    /// </summary>
    /// <param name="port">A port this sensor is assigned to.</param>
    /// <param name="id">An id of this sensor. Used for deserializing.</param>
    public Sensor(int port, int? id = null) : base(port, id)
    {
        this.Name = "No-name sensor";
        this.Port = port;
        this.LastMeasurement = new Measurement();
        this.State = ItemState.On;
    }

    /// <summary>
    /// Checks if given <paramref name="obj"/> has same basic properties
    /// (excluding ids) and same port as this instance.
    /// </summary>
    /// <param name="obj">The object to compare this instance to.</param>
    /// <returns>True if <paramref name="obj"/> is a Sensor
    /// and it has the same properties. False otherwise or
    /// if <paramref name="obj"/> is null.</returns>
    public override bool Equals(object? obj)
    {
        if (obj is null) return false;
        if (!(obj is Sensor)) return false;

        Sensor comparedSensor = obj as Sensor;
        if (!base.Equals(comparedSensor)) return false;

        bool hasSamePort = this.Port == comparedSensor.Port;

        return hasSamePort;
    }
    // VS wanted me so badly (⌐■_■) to override this method
    // because of overwritten Equals()
    public override int GetHashCode() { return base.GetHashCode(); }

    public override string ToString()
    {
        string sensorLine = $"[Sensor]\n" +
            $"{base.ToString()}\n" +
            $"Port: {this.Port}";

        return sensorLine;
    }
}