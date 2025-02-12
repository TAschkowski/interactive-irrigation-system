using System;
using System.Collections.Generic;

namespace Desktop_App.Storage.Serializers
{
    /// <summary>
    /// A (De-)Serializer class that specifies on
    /// dealing with Actor objects.
    /// </summary>
    internal class ActorSerializer : ItemSerializer, ISerializer
    {
        // Actor's unique property's key
        private readonly string PortPropertyKey = "port";

        public override string Serialize(Item item)
        {
            // Serializing basic properties
            Actor actor = item as Actor;
            string serializedActor = base.SerializeBasicProperties(actor);
            // and the unique one as well (　・ω・)
            serializedActor += $"{this.PortPropertyKey}{this.KeyValueSeparator}{actor.Port}";

            return serializedActor;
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

            // Creating an actor from deserialized data
            Actor deserializedActor = this.ItemManager.CreateActor(port);
            return deserializedActor;
        }
    }
}