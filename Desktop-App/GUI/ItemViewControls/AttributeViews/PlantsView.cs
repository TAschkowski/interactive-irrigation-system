using System.Collections.Generic;
using System.Windows.Forms;

namespace Desktop_App.GUI.ItemControls.AttributeViews
{
    /// <summary>
    /// A WF's UserControl element that provides
    /// preview functionality of Plant's unique properties.
    /// </summary>
    public partial class PlantsView : UserControl
    {
        public PlantsView(Plant plant)
        {
            InitializeComponent();

            // Getting plant's attributes signed by names
            Attribute?[] plantAttributes =
            {
                plant.Moisture,
                plant.Temperature,
                plant.Lighting
            };

            // Showing attributes's information
            foreach (Attribute attribute in plantAttributes)
                this.FillAttributeStats(attribute);
        }

        /// <summary>
        /// Shows information of the given <paramref name="attribute"/>.
        /// </summary>
        /// <param name="attribute">The attribute to provide information about.</param>
        private void FillAttributeStats(Attribute? attribute)
        {
            this.ShowLastMeasurement(attribute);

            // Casting range separately to keep lines short
            string rangeline = attribute?.Range[0] is null ?
                "undefined" : $"[{string.Join(", ", attribute.Range)}]";
            // Packaging attributes to easily access their GUI elements
            // in form: {attribute's mid Id (name), value}
            Dictionary<string, string> attributeProperties =
                new Dictionary<string, string>()
                {
                    { "Range", rangeline },
                    { "Sensor", attribute?.Sensor?.Name ?? "unassigned" },
                    { "Actor", attribute?.Actor?.Name ?? "unassigned" }
                };

            // Showing attribute's properties
            foreach (string propertyId in attributeProperties.Keys)
            {
                // Accessing related label
                string labelId = attribute.Type.ToString() + propertyId + "Label";
                Label propertyLabel =
                    this.AttributesTable.Controls.Find(labelId, false)[0] as Label;
                
                // Showing related information
                string propertyText = attributeProperties[propertyId];
                propertyLabel.Text += " " + propertyText;

                // Assigning a tool tip for the case a name is too long
                this.NameTip.SetToolTip(propertyLabel, propertyText);
            }
        }
        /// <summary>
        /// Provides last measurement saved in the sensor
        /// that's assigned to given <paramref name="attribute"/>.
        /// </summary>
        /// <param name="attribute">The attribute to provide last measurement of.</param>
        private void ShowLastMeasurement(Attribute? attribute)
        {
            // Accessing related measurement's text box
            string measurementBoxId = attribute.Type.ToString() + "TextBox";
            TextBox measurementBox =
                this.AttributesTable.Controls.Find(measurementBoxId, false)[0] as TextBox;

            // Preparing measurement
            string measurementLine = "unassigned";
            // If attribute has assigned sensor
            if (!(attribute.Sensor is null))
            {
                // and it's active
                if (attribute.Sensor.State == ItemState.Off)
                    measurementLine = "Sensor disabled";
                else
                {
                    // requesting newest measurement
                    float? measurement = attribute.Sensor.LastMeasurement.Value;
                    measurementLine = measurement is null ?
                        "No data" : $"{measurement}";
                }
            }

            // Showing prepared/received measurement
            measurementBox.Text = measurementLine;
        }
    }
}