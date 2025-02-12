namespace Desktop_App.Storage.Serializers
{
    internal interface ISerializer
    {
        public string Serialize(Item item);
        public Item Deserialize(string serializedItem);
    }
}