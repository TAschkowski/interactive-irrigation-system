using System;

/// <summary>
/// An abstract class that contains
/// basic properties of Plants/Actors/Sensors classes.
/// </summary>
public abstract class Item
{
    /// <summary>
    /// An initial identifier of an item.
    /// Should be set manually
    /// only while creating a deserialized one.
    /// </summary>
    public readonly int Id;
    public string Name { get; set; }
    public string Description { get; set; }

    public ItemState State { get; set; }

    /// <summary>
    /// An ItemState[] of all states this object is allowed to have.
    /// </summary>
    public virtual ItemState[] AllowedStates
    {
        get
        {
            return new ItemState[6]
            {
                ItemState.Off,
                ItemState.On,
                ItemState.Dead,
                ItemState.Sick,
                ItemState.Ok,
                ItemState.Good
            };
        }
    }

    protected Item(int port = 0, int? id = null)
    {
        Random rnd = new Random();
        // Assigning an id in case of deserialization
        this.Id = id ?? (port >= 0 ? (port + rnd.Next(50)) - 1 : 10 * rnd.Next(100) - 2);

        this.Name = "Item name";
        this.Description = "Item description";
        this.State = ItemState.Off;
    }

    /// <summary>
    /// Checks if given <paramref name="compareItem"/> has the same
    /// name and description as inherited instance.
    /// </summary>
    /// <param name="compareItem">The item to compare this instance to.</param>
    /// <returns>True if names and descriptions match.
    /// False otherwise or if the given <paramref name="compareItem"/> is null.</returns>
    protected bool Equals(Item? compareItem)
    {
        if (compareItem is null) return false;

        bool hasSameName = this.Name == compareItem.Name;
        bool hasSameDescription = this.Description == compareItem.Description;

        return hasSameName && hasSameDescription;
    }
    // VS wanted me so badly (⌐■_■) to override this method
    // because of overwritten Equals()
    public override int GetHashCode() { return base.GetHashCode(); }

    public override string ToString()
    {
        string itemLine = $"Id: {this.Id}\n" +
            $"Name: {this.Name}\n" +
            $"State: {this.State}";

        return itemLine;
    }
}
public enum ItemState
{
    Off,
    On,
    Dead,
    Sick,
    Ok,
    Good
}