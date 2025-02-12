using System;
using System.Collections.Generic;
using System.Linq;

namespace Desktop_App.Storage.Serializers
{
    /// <summary>
    /// A (De-)Serializer class that specifies on
    /// dealing with Plant objects.
    /// </summary>
    internal class PlantSerializer : ItemSerializer, ISerializer
    {
        // Specific plant's serialization separator
        private readonly char AttributePropertySeparator = '+';
        private readonly char PropertyKeyValueSeparator = '=';
        private readonly char ValueSubSeparator = '/';
        // Plant's attributes' properties' keys
        private readonly string MoisturePropertyKey = "moisture";
        private readonly string TemperaturePropertyKey = "temperature";
        private readonly string LightingPropertyKey = "lighting";
        // Single attribute's properties' keys
        private string ActorPropertyKey = "actor";
        private string SensorPropertyKey = "sensor";
        private string RangePropertyKey = "range";
        private string TypePropertyKey = "type";
        // Deserialized devices to assign to plant's attributes
        private List<Item>? AvailableDevices;
        // Plant's attributes (Moisture/Temperature/Lighting)
        private Dictionary<string, string> AttributeDict;

        public PlantSerializer(List<Item> devices = null) : base()
        {
            this.AvailableDevices = devices ?? new List<Item>();
            this.AttributeDict = new Dictionary<string, string>();
        }

        public override string Serialize(Item item)
        {
            // Serializing basic properties
            Plant plant = item as Plant;
            string serializedPlant = base.SerializeBasicProperties(plant);
            // and the unique as well (　・ω・)
            Dictionary<string, Attribute> attributes =
                new Dictionary<string, Attribute>()
                {
                    { this.MoisturePropertyKey, plant.Moisture },
                    { this.TemperaturePropertyKey, plant.Temperature },
                    { this.LightingPropertyKey, plant.Lighting }
                };
            foreach (string attributeKey in attributes.Keys)
            {
                serializedPlant += $"{attributeKey}{this.KeyValueSeparator}";
                serializedPlant += this.SerializeAttribute(attributes[attributeKey]);
                serializedPlant += this.PropertySeparator;
            }

            // Removing the last separator since it causes
            // crashes while deserializing (◕`╭╮´◕)
            serializedPlant =
                serializedPlant.Remove(serializedPlant.Length - 1);

            return serializedPlant;
        }
        /// <summary>
        /// Serializes a plant's attribute to a string.
        /// </summary>
        /// <param name="attribute">The attribute to serialize.</param>
        /// <returns>A serialized string of given
        /// <paramref name="attribute"/>.</returns>
        private string SerializeAttribute(Attribute attribute)
        {
            // Preparing attribute's properties
            Sensor sensor = attribute?.Sensor;
            string serializedSensor = sensor is null ?
                $"unassigned{this.ValueSubSeparator}unassigned" :
                $"{sensor.Name}{this.ValueSubSeparator}{sensor.Id}";

            Actor actor = attribute?.Actor;
            string serializedActor = actor is null ?
                $"unassigned{this.ValueSubSeparator}unassigned" :
                $"{actor.Name}{this.ValueSubSeparator}{actor.Id}";

            float?[] range = attribute.Range;
            string serializedRange = $"{range[0] ?? 0}{this.ValueSubSeparator}{range[1] ?? 0}";

            AttributeType type = attribute.Type;
            string serializedType = ((int)type).ToString();

            // Packing them for utilized access
            Dictionary<string, string> serializedProperties = new Dictionary<string, string>()
            {
                { this.SensorPropertyKey, serializedSensor },
                { this.ActorPropertyKey, serializedActor },
                { this.RangePropertyKey, serializedRange },
                { this.TypePropertyKey, serializedType }
            };
            
            // and serializing them
            string serializedAttribute = "";
            foreach (string propertyKey in serializedProperties.Keys)
            {
                serializedAttribute += $"{propertyKey}{this.PropertyKeyValueSeparator}";
                serializedAttribute += serializedProperties[propertyKey];
                serializedAttribute += this.AttributePropertySeparator;
            }

            // Removing the last separator since it causes
            // crashes while deserializing (◕`╭╮´◕)
            serializedAttribute = 
                serializedAttribute.Remove(serializedAttribute.Length - 1);

            return serializedAttribute;
        }

        public override Item Deserialize(string itemProperties)
        {
            Attribute[] attributes = new Attribute[3];
            try
            {
                // Trying to deserialize basic properties
                base.FillPropertiesDict(itemProperties);
                base.DeserializeBasicProperties();
            }
            // If no id was deserialized, abort whole deserialization
            // in order to avoid possible items' collisions
            catch (MissingMemberException) { return null; }

            string[] attributeKeys =
            {
                this.MoisturePropertyKey,
                this.TemperaturePropertyKey,
                this.LightingPropertyKey
            };
            // Deserializing plant's attributes
            for (int i = 0; i < attributes.Length; i++)
            {
                string attributeLine;
                try { attributeLine = this.PropertiesDict[attributeKeys[i]]; }
                // If data was corrupted, consider an attribute undefined (null)
                catch (KeyNotFoundException) { continue; }

                attributes[i] = DeserializeAttribute(attributeLine);
            }

            // Creating an actor from deserialized data
            Plant deserializedPlant = this.ItemManager.CreatePlant(attributes);
            return deserializedPlant;
        }
        /// <summary>
        /// Deserializes given string into a plant's attribute.
        /// </summary>
        /// <param name="attributeLine">The serialized attribute to
        /// turn into Attribute object.</param>
        /// <returns>An Attribute object that was serialized by given
        /// <paramref name="attributeLine"/>.</returns>
        private Attribute DeserializeAttribute(string attributeLine)
        {
            // Removing the rest from last attribute
            this.AttributeDict.Clear();
            // and preparing this one to being processed
            this.FillAttributeDict(attributeLine);

            // Accessing singe attribute's properties
            Sensor attributeSensor = this.DeserializeDevice(this.SensorPropertyKey) as Sensor;
            Actor attributeActor = this.DeserializeDevice(this.ActorPropertyKey) as Actor;
            float?[] range = this.DeserializeRange(this.RangePropertyKey);
            AttributeType type = this.DeserializeType(this.TypePropertyKey);

            return new Attribute(attributeSensor, attributeActor, range, type);
        }
        /// <summary>
        /// Deserializes a string stored in AttributeDict at <paramref name="deviceKey"/>
        /// either into a Sensor or Actor.
        /// </summary>
        /// <param name="deviceKey">The key of device's string to deserialize.</param>
        /// <returns>An Item object that was serialized by accessed string
        /// or null if deserialization failed.</returns>
        private Item? DeserializeDevice(string deviceKey)
        {
            try
            {
                // Accessing the device's string
                string[] deviceProperties =
                    this.AttributeDict[deviceKey].Split(this.ValueSubSeparator);
                // If device properties were corrupted
                if (deviceProperties.Length != 2)
                    throw new NullReferenceException();
                // or if device wasn't assigned,
                if (deviceProperties[0] == "unassigned")
                    throw new NullReferenceException();
                // or if there's no devices deserialized previously
                // to search from, return null
                if (this.AvailableDevices.Count == 0)
                    throw new NullReferenceException();

                // Getting exact sensor assigned to this attribute
                IEnumerable<Item> cachedDevice =
                    from device in this.AvailableDevices
                    where deviceProperties[0] == device.Name &&
                          deviceProperties[1] == device.Id.ToString()
                    select device;
                // If no device matched,
                // an InvalidOperationException will be thrown
                Item attributeDevice = cachedDevice.First();

                return attributeDevice;
            }
            catch (KeyNotFoundException) { return null; }
            catch (NullReferenceException) { return null; }
            catch (InvalidOperationException) { return null; }
        }
        /// <summary>
        /// Deserializes a string stored in AttributeDict at <paramref name="rangeKey"/>
        /// into a float?[2].
        /// </summary>
        /// <param name="rangeKey">The key of range's string to deserialize.</param>
        /// <returns>A float?[2] filled with deserialized values
        /// or with null, if deserialization failed.</returns>
        private float?[] DeserializeRange(string rangeKey)
        {
            try
            {
                // Accessing the range's string
                string[] rangeProperties =
                this.AttributeDict[rangeKey].Split(this.ValueSubSeparator);

                // Getting the range's values
                float minRange = 0;
                float.TryParse(rangeProperties[0], out minRange);

                float maxRange = 0;
                float.TryParse(rangeProperties[1], out maxRange);
                // and checking if it wasn't defined or corrupted
                if (minRange >= maxRange)
                    throw new NullReferenceException();
                
                return new float?[]{ minRange, maxRange };
            }
            catch (KeyNotFoundException) { return new float?[2]; }
            catch (NullReferenceException) { return new float?[2]; }
        }
        /// <summary>
        /// Deserializes a string stored in AttributeDict at <paramref name="typeKey"/>
        /// into a AttributeType enum's value.
        /// </summary>
        /// <param name="typeKey">The key of type's string to deserialize.</param>
        /// <returns>An AttributeType enum's value
        /// or AttribtueType.None, if deserialization failed.</returns>
        private AttributeType DeserializeType(string typeKey)
        {
            try
            {
                // Accessing the type's string
                string typeProperty = this.AttributeDict[typeKey];

                // Getting the type's value
                int type = 0;
                // and checking if it wasn't corrupted
                if (!int.TryParse(typeProperty, out type))
                    throw new NullReferenceException();

                return (AttributeType)type;
            }
            catch (KeyNotFoundException) { return AttributeType.None; }
            catch (NullReferenceException) { return AttributeType.None; }
        }

        /// <summary>
        /// Extracts properties of single plant's attribute
        /// to a dictionary for easier and understandable access.
        /// If serialized data was corrupted, null will be set
        /// for missing properties.
        /// </summary>
        /// <param name="attributeLine">The attribute's string
        /// to split into single properties.</param>
        private void FillAttributeDict(string attributeLine)
        {
            // Splitting string into properties
            string[] separatedProperties = attributeLine.Split(this.AttributePropertySeparator);
            foreach (string singleProperty in separatedProperties)
            {
                // where each of them is stored as "key:value" string
                string[] keyValue = singleProperty.Split(this.PropertyKeyValueSeparator);
                // If a single property was corrupted, skip
                if (keyValue.Length != 2) continue;

                this.AttributeDict.Add(keyValue[0], keyValue[1]);
            }

            // Checking for missing keys
            string[] basicPropertiesKeys =
            {
                this.MoisturePropertyKey,
                this.TemperaturePropertyKey,
                this.LightingPropertyKey
            };
            // and marking ones with default value (null)
            foreach (string key in basicPropertiesKeys)
                if (!this.AttributeDict.Keys.Contains(key))
                    this.AttributeDict.Add(key, null);
        }
    }
}