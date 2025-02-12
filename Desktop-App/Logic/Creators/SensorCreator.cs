namespace Desktop_App.Logic.Creators
{
    /// <summary>
    /// A creator class that specifies on providing new Sensors.
    /// </summary>
    internal class SensorCreator : ItemCreator, ICreator
    {
        public int SensorPort { get; set; }

        public SensorCreator(int port = 0) : base()
        {
            this.ItemName = "No-name sensor";
            this.SensorPort = port;
        }

        /// <summary>
        /// Creates a Sensor out of predefined properties.
        /// </summary>
        /// <returns>A Sensor with set name/description and port.</returns>
        public override Item CreateItem()
        {
            Sensor sensor = new Sensor(this.SensorPort, this.ItemId);

            sensor.Name = this.ItemName;
            sensor.Description = this.ItemDescription;

            return sensor;
        }
    }
}