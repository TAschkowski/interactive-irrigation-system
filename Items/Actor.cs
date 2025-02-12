#nullable enable
/// <summary>
/// A class that represents
/// a real pump, heater or lamp.
/// </summary>
public class Actor : Item
{
    public int Port { get; set; }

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
    /// Creates a new Actor.
    /// </summary>
    /// <param name="port">A port this actor is assigned to.</param>
    /// <param name="id">An id of this actor. Used for deserializing.</param>
    public Actor(int port, int? id = null) : base(port, id)
    {
        this.Name = "No-name actor";
        this.Port = port;
        this.State = ItemState.Off;
    }

    /// <summary>
    /// Checks if given <paramref name="obj"/> has same basic properties
    /// (excluding ids) and same port as this instance.
    /// </summary>
    /// <param name="obj">The object to compare this instance to.</param>
    /// <returns>True if <paramref name="obj"/> is an Actor
    /// and it has the same properties. False otherwise or
    /// if <paramref name="obj"/> is null.</returns>
    public override bool Equals(object? obj)
    {
        if (obj is null) return false;
        if (!(obj is Actor)) return false;
        
        Actor comparedActor = obj as Actor;
        if (!base.Equals(comparedActor)) return false;

        bool hasSamePort = this.Port == comparedActor.Port;

        return hasSamePort;
    }
    // VS wanted me so badly (⌐■_■) to override this method
    // because of overwritten Equals()
    public override int GetHashCode() { return base.GetHashCode(); }

    public override string ToString()
    {
        string actorLine = $"[Actor]\n" +
            $"{base.ToString()}\n" +
            $"Port: {this.Port}";

        return actorLine;
    }
}