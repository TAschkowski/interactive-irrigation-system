namespace Desktop_App.Logic.Creators
{
    /// <summary>
    /// A creator class that specifies on providing new Plants.
    /// </summary>
    internal class PlantCreator : ItemCreator, ICreator
    {
        public Attribute?[] Attributes { get; set; }

        public PlantCreator(Attribute?[] attributes) : base()
        {
            this.ItemName = "No-name plant";
            this.Attributes = attributes ?? new Attribute[3];
        }

        /// <summary>
        /// Creates a Plant out of predefined properties.
        /// </summary>
        /// <returns>A Plant with set name/description and attributes.</returns>
        public override Item CreateItem()
        {
            Plant plant = new Plant(this.ItemName, this.ItemId);
            plant.Description = this.ItemDescription;

            plant.Moisture = this.Attributes[0];
            plant.Temperature = this.Attributes[1];
            plant.Lighting = this.Attributes[2];

            return plant;
        }
    }
}