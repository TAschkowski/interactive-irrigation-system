namespace Desktop_App.Logic.Creators
{
    /// <summary>
    /// A parent class of all ItemCreators
    /// that defines basic properties and methods
    /// to create a Plant/Actor/Sensor.
    /// </summary>
    internal abstract class ItemCreator : ICreator
    {
        /// <summary>
        /// ! This property is used for creation 
        /// ! of deserialized items only.
        /// </summary>
        public int? ItemId;

        public string ItemName;
        public string ItemDescription;

        protected ItemCreator()
        {
            this.ItemId = null;
            this.ItemName = "No-name item";
            this.ItemDescription = "No description provided.";
        }

        /// <summary>
        /// An abstract method for creation of an Item
        /// with specified basic and unique properties.
        /// </summary>
        public abstract Item CreateItem();
    }
}