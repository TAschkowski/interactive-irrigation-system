using System;
using System.Collections.Generic;

namespace Desktop_App.Storage.Serializers
{
    /// <summary>
    /// A (De-)Serializer class that specifies on
    /// dealing with Sensor objects.
    /// </summary>
    internal class SensorSerializer : ItemSerializer, ISerializer
    {
        // Sensor's unique property's key
        private readonly string PortPropertyKey = "port";

        public override string Serialize(Item item)
        {
            // Serializing basic properties
            Sensor sensor = item as Sensor;
            string serializedSensor = SerializeBasicProperties(sensor);
            // and the unique one as well (　・ω・)
            serializedSensor += $"{this.PortPropertyKey}{this.KeyValueSeparator}{sensor.Port}";

            return serializedSensor;
        }
        public override Item Deserialize(string serializedItem)
        {
            int port = 0;
            try
            {
                // Trying to deserialize basic properties
                base.FillPropertiesDict(serializedItem);
                base.DeserializeBasicProperties();

                // If port value was corrupted,
                // set a default value and update while requesting
                // data from controller (not implemented yet (◕╭╮◕✿))
                int.TryParse(this.PropertiesDict[this.PortPropertyKey], out port);
            }
            // If no id was deserialized, abort whole deserialization
            // in order to avoid possible items' collisions
            catch (MissingMemberException) { return null; }
            // In case port property was corrupted, use default value (0)
            catch (KeyNotFoundException) { }

            // Creating a sensor from deserialized data
            Sensor deserializedSensor = this.ItemManager.CreateSensor(port);
            return deserializedSensor;
        }
    }
}