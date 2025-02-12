using Desktop_App.Logic;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Desktop_App.Storage.Serializers
{
    /// <summary>
    /// A parent class of all (De-)Serializers
    /// that defines basic properties and methods
    /// of (de-)serialization.
    /// </summary>
    internal abstract class ItemSerializer : ISerializer
    {
        // Serialization separators
        protected readonly char PropertySeparator = ';';
        protected readonly char KeyValueSeparator = ':';
        // Basic properties' keys
        protected readonly string IdPropertyKey = "id";
        protected readonly string NamePropertyKey = "name";
        protected readonly string DescriptionPropertyKey = "description";
        protected readonly string StatePropertyKey = "state";
        // Basic auto-properties' values
        protected int? DeserializedId { get; set; }
        protected ItemState? DeserializedState { get; set; }

        // A dictionary to store properties to deserialize
        protected Dictionary<string, string> PropertiesDict;

        // An ItemManager to create items while deserializing
        protected ItemManager ItemManager;

        protected ItemSerializer()
        {
            this.PropertiesDict = new Dictionary<string, string>();
            this.ItemManager = new ItemManager();
        }

        /// <summary>
        /// Serializes an <paramref name="item"/>
        /// to a string in form type|properties.
        /// </summary>
        /// <param name="item">An item to serialize.</param>
        /// <returns>A serialized Item as string.</returns>
        public abstract string Serialize(Item item);
        /// <summary>
        /// Deserializes given <paramref name="itemProperties"/>
        /// to an Item object.
        /// </summary>
        /// <param name="itemProperties">The string with item's 
        /// properties.</param>
        /// <returns>An Item object defined by given
        /// <paramref name="itemProperties"/>.</returns>
        public abstract Item Deserialize(string itemProperties);
        
        /// <summary>
        /// Serializes Item's standard properties to a string.
        /// </summary>
        /// <param name="item">The item to serialize basic properties of.</param>
        /// <returns>A serialized string with id, name, description and state
        /// of the <paramref name="item"/>.</returns>
        protected string SerializeBasicProperties(Item item)
        {
            // Packing properties for utilized access
            Dictionary<string, string> itemProperies = new Dictionary<string, string>()
            {
                { this.IdPropertyKey, item.Id.ToString() },
                { this.NamePropertyKey, item.Name },
                { this.DescriptionPropertyKey, item.Description },
                { this.StatePropertyKey, ((int)item.State).ToString() }
            };

            // and simply turning them into a string (✿◠‿◠)
            string serializedBasicProperties = "";
            foreach (string propertyKey in itemProperies.Keys)
            {
                serializedBasicProperties += $"{propertyKey}{this.KeyValueSeparator}";
                serializedBasicProperties += $"{itemProperies[propertyKey]}";
                serializedBasicProperties += this.PropertySeparator;
            }

            return serializedBasicProperties;
        }
        /// <summary>
        /// Saves Item's standard properties to inner ItemManager.
        /// If any property other than id can be deserialized, it'll
        /// be set to default value.
        /// </summary>
        /// <exception cref="MissingMemberException">
        /// A MissingMemberException will be thrown,
        /// if no id can be deserialized.
        /// </exception>
        protected void DeserializeBasicProperties()
        {
            // Saving basic properties in ItemManager
            // for easier items' creation
            try
            {
                // Checking if id was extracted from serialized data
                int port = 0;
                if (!int.TryParse(this.PropertiesDict[this.IdPropertyKey], out port))
                    throw new ArgumentNullException("id");

                this.ItemManager.ManagedId = port;

                // Checking if state was extracted from serialized data
                int state = 0;
                if (!int.TryParse(this.PropertiesDict[this.StatePropertyKey], out state))
                    throw new ArgumentNullException("state");

                this.ItemManager.ManagedState = (ItemState)state;
            }
            catch (ArgumentNullException ane)
            {
                // If no state was deserialized,
                // it might be set to default value (null)
                if (ane.Message == "state")
                    this.ItemManager.ManagedState = null;

                // but if no id was deserialized,
                // no object should be deserialized either
                // to avoid items' collisions (╯︵╰,)
                if (ane.Message == "id")
                    throw new MissingMemberException();
            }

            this.ItemManager.ManagedName =
                this.PropertiesDict[this.NamePropertyKey];
            this.ItemManager.ManagedDescription =
                this.PropertiesDict[this.DescriptionPropertyKey];
        }
        /// <summary>
        /// Extracts serialized properties into a dictionary
        /// for easier and understandable access.
        /// If serialization was corrupted, null will be set
        /// for missing properties.
        /// </summary>
        /// <param name="propertiesLine">The serialized properties
        /// to extract.</param>
        protected void FillPropertiesDict(string propertiesLine)
        {
            // Removing cache from the last plant
            this.PropertiesDict.Clear();
            // Splitting string into properties
            string[] separatedProperties =
                propertiesLine.Split(this.PropertySeparator);
            foreach (string singleProperty in separatedProperties)
            {
                // where each of them is stored as "key:value" string
                string[] keyValue = singleProperty.Split(this.KeyValueSeparator);
                // If a single property was corrupted, skip
                if (keyValue.Length != 2) continue;

                this.PropertiesDict.Add(keyValue[0], keyValue[1]);
            }

            // Checking for missing keys
            string[] basicPropertiesKeys =
            {
                this.IdPropertyKey,
                this.NamePropertyKey,
                this.DescriptionPropertyKey,
                this.StatePropertyKey
            };
            // and marking ones with default value (null)
            foreach (string key in basicPropertiesKeys)
                if (!this.PropertiesDict.Keys.Contains(key))
                    this.PropertiesDict.Add(key, null);
        }
    }
}