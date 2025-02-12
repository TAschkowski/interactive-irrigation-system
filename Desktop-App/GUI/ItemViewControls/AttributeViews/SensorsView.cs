using Desktop_App.Logic;
using System.Collections.Generic;
using System.Windows.Forms;

namespace Desktop_App.GUI.ItemControls.AttributeViews
{
    /// <summary>
    /// A WF's UserControl element that provides
    /// preview functionality of Sensor's unique properties.
    /// </summary>
    public partial class SensorsView : UserControl
    {
        /// <summary>
        /// The sensor this preview control is created for.
        /// </summary>
        private readonly Sensor ReferencedSensor;
        /// <summary>
        /// The list of plants the referenced sensor is assigned to
        /// at least one attribute to.
        /// </summary>
        private readonly List<Plant> AssignedPlants;

        public SensorsView(Sensor sensor, List<Plant> plantsCache)
        {
            InitializeComponent();
            this.ReferencedSensor = sensor;
            this.AssignedPlants = new List<Plant>();

            // Showing sensor's information
            this.PortTextBox.Text = sensor.Port.ToString();
            foreach (Plant plant in plantsCache)
            {
                // Getting plant's attributes signed by names
                Attribute?[] plantAttributes =
                {
                    plant.Moisture,
                    plant.Temperature,
                    plant.Lighting
                };

                // Looking for attributes referenced sensor is assigned to
                char[] assignments =
                    this.PickAssignedAttributes(plantAttributes);

                // If referenced sensor isn't assigned to a plant, skip it
                if (assignments.Length == 0)
                    continue;
                // Show assignment to the user otherwise
                this.FillAssignmentTextBox(plant.Name, assignments);
                // and cache the plant
                this.AssignedPlants.Add(plant);
            }

            // Getting actual measurement from the controller
            if (sensor.State == ItemState.On)
                this.UpdateSensorValue();
        }

        /// <summary>
        /// Shows a request to ESP32 in order to get
        /// the newest measurement of a sensor and shows it on the screen.
        /// All plants the referenced sensor is assigned to will update
        /// their states as well.
        /// </summary>
        public async void UpdateSensorValue()
        {
            ItemManager itemManager = new ItemManager();
            // Sending a measuring requests and
            // updating plants the referenced sensor is assigned to
            foreach (Plant plant in this.AssignedPlants)
                await itemManager.UpdatePlantState(plant);
            
            // Processing answer
            float? measurement =
                    this.ReferencedSensor.LastMeasurement.Value;
            string measurementLine = measurement is null ?
                "No data" : measurement.ToString();

            // and showing received/default value
            this.MeasurementTextBox.Text = measurementLine;
        }

        /// <summary>
        /// Searches for attributes referenced sensor is assigned to.
        /// </summary>
        /// <param name="plantAttributes">Attributes to search at.</param>
        /// <returns>A char[] of attribute names (first letters)
        /// the referenced sensor is assigned to.</returns>
        private char[] PickAssignedAttributes(Attribute?[] plantAttributes)
        {
            List<char> assignments = new List<char>();
            foreach (Attribute attribute in plantAttributes)
            {
                if (attribute?.Sensor is null)
                    continue;

                if (attribute.Sensor.Equals(this.ReferencedSensor))
                    assignments.Add(attribute.Type.ToString()[0]);
            }

            return assignments.ToArray();
        }
        /// <summary>
        /// Shows text about matched plant's attributes' assignments.
        /// </summary>
        /// <param name="plantName">The name of a plant to provide attributes' info about.</param>
        /// <param name="assignments">The attributes the referenced sensor is assigned to.</param>
        private void FillAssignmentTextBox(string plantName, char[] assignments)
        {
            this.AssignmentTextBox.Text += $"- {plantName} " +
                $"({string.Join("", assignments)})\n";
        }
    }
}