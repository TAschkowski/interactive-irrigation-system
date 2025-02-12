using System;

/// <summary>
/// A struct that represents a single measurement
/// of a sensor.
/// </summary>
public struct Measurement
{
    public DateTime Date { get; set; }
    public float? Value { get; set; }
}