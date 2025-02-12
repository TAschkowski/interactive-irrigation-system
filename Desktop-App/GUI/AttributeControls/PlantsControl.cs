using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;

namespace Desktop_App.GUI.AttributeControls
{
    /// <summary>
    /// A WF's UserControl element that provides
    /// modification functionality of Plant's unique properties.
    /// </summary>
    public partial class PlantsControl : UserControl
    {
        /// <summary>
        /// The plant this control is created for.
        /// </summary>
        private Plant ReferencedPlant;
        /// <summary>
        /// The list of sensors and actors that can be assigned
        /// to any plant's attribute.
        /// </summary>
        private List<Item> AvailableDevices;

        public PlantsControl(List<Item>? devices = null, Plant plant = null)
        {
            InitializeComponent();

            this.ReferencedPlant = plant;
            this.AvailableDevices = devices ?? new List<Item>();

            // Getting plant's attributes signed by names
            Attribute?[] plantAttributes =
            {
                plant?.Moisture,
                plant?.Temperature,
                plant?.Lighting
            };

            // Showing defined ones
            foreach (Attribute attribute in plantAttributes)
            {
                bool isUndefined = attribute?.Range[0] is null &&
                                   attribute?.Range[1] is null;
                if (isUndefined)
                    continue;

                // Checking the attribute's check box to call respective event
                CheckBox attributeCheckBox =
                    this.Controls.Find($"{attribute.Type}CheckBox", false)[0] as CheckBox;
                attributeCheckBox.Checked = true;
            }
        }

        #region Provision Methods

        /// <summary>
        /// Summarizes information of attribute's of
        /// given <paramref name="attributeType"/>.
        /// </summary>
        /// <param name="attributeType">The type of attribute
        /// to provide information about.</param>
        /// <returns>An Attribute object with assigned
        /// Sensor, Actor and Range.</returns>
        public Attribute GetAttribute(AttributeType attributeType)
        {
            Item[] assignedDevices = this.GetAssignedDevices(attributeType.ToString());
            float?[] attributeRange = this.GetAttributeRanges(attributeType.ToString());

            Sensor assignedSensor = assignedDevices[0] as Sensor;
            Actor assignedActor = assignedDevices[1] as Actor;

            Attribute newAttribute =
                new Attribute(assignedSensor,
                              assignedActor,
                              attributeRange,
                              attributeType);
            
            return newAttribute;
        }
        /// <summary>
        /// Provides range's values of attribute
        /// with given <paramref name="attributeName"/>.
        /// </summary>
        /// <param name="attributeName">The name of attribute to provide info about.</param>
        /// <returns>A float[min, max] attribute's range or
        /// float[null, null], if no attribute was defined.</returns>
        /// <exception cref="FormatException">If an input value wasn't a
        /// number, a FormatException will be thrown.</exception>
        private float?[] GetAttributeRanges(string attributeName)
        {
            float?[] attributeRanges = new float?[2];

            TextBox[] rangeTextBoxes = this.GetRangeTextBoxes(attributeName);

            for (int i = 0; i < 2; i++)
            {
                // If check box isn't set, skip
                if (!rangeTextBoxes[i].Visible)
                    continue;

                // Trying to convert user's input to a number
                float parsedRangeValue = 0;
                if (float.TryParse(rangeTextBoxes[i].Text, out parsedRangeValue))
                {
                    attributeRanges[i] = parsedRangeValue;
                    continue;
                }

                // If failed, notify the user
                string rangeSide = i == 0 ? "minimum" : "maximum";
                throw new FormatException(
                    $"{attributeName} {rangeSide} must be a number.");
            }

            // If given [min, max] range is unacceptable, notify the user
            if (attributeRanges[0] >= attributeRanges[1] ||
                (attributeRanges[0] <= 0 &&
                attributeRanges[1] <= 0))
                throw new FormatException($"{attributeName}'s range is invalid.");
            
            return attributeRanges;
        }
        /// <summary>
        /// Provides devices that were assigned to attribute with
        /// given <paramref name="attributeName"/>.
        /// </summary>
        /// <param name="attributeName">The name of attribute to provide info about.</param>
        /// <returns>An Item[Sensor, Actor] of assigned devices or
        /// Item[null, null], if the attribute wasn't defined.</returns>
        /// <exception cref="NullReferenceException">If no Actor or Sensor was assigned
        /// to a defined attribute, a NullReferenceException will be thrown.</exception>
        private Item[] GetAssignedDevices(string attributeName)
        {
            Item[] assignedDevices = new Item[2];

            ComboBox[] deviceComboBoxes = this.GetDeviceComboBoxes(attributeName);

            for (int i = 0; i < 2; i++)
            {
                // If attribute isn't defined, skip
                if (!deviceComboBoxes[i].Visible)
                    continue;
                // Check, if it's fully defined otherwise
                if (!(deviceComboBoxes[i].SelectedItem is null))
                {
                    assignedDevices[i] = deviceComboBoxes[i].SelectedItem as Item;
                    continue;
                }

                // If it's not, notify the user
                string deviceType = i == 0 ? "sensor" : "actor";
                throw new NullReferenceException($"No {deviceType} " +
                    $"for {attributeName} attribute was selected.");
            }

            return assignedDevices;
        }

        #endregion
        #region CheckBoxes' Check Events

        private void MoistureCheckBox_CheckedChanged(object sender, EventArgs e)
        {
            Attribute? plantAttribute = this.ReferencedPlant?.Moisture;
            AttributeType attributeType = AttributeType.Moisture;

            this.HandleCheckBoxChange(sender, plantAttribute, attributeType);
        }
        private void TemperatureCheckBox_CheckedChanged(object sender, EventArgs e)
        {
            Attribute? plantAttribute = this.ReferencedPlant?.Temperature;
            AttributeType attributeType = AttributeType.Temperature;

            this.HandleCheckBoxChange(sender, plantAttribute, attributeType);
        }
        private void LightingCheckBox_CheckedChanged(object sender, EventArgs e)
        {
            Attribute? plantAttribute = this.ReferencedPlant?.Lighting;
            AttributeType attributeType = AttributeType.Lighting;

            this.HandleCheckBoxChange(sender, plantAttribute, attributeType);
        }

        private void HandleCheckBoxChange(object sender,
                                          Attribute? plantAttribute,
                                          AttributeType attributeType)
        {
            TextBox[] rangeTextBoxes =
                this.GetRangeTextBoxes(attributeType.ToString());
            ComboBox[] deviceComboBoxes =
                this.GetDeviceComboBoxes(attributeType.ToString());

            bool isVisible = (sender as CheckBox).Checked;
            if (isVisible)
                this.FillAttributeRow(plantAttribute, attributeType);

            this.ChangeTextBoxVisibility(rangeTextBoxes, isVisible);
            this.ChangeComboBoxVisibility(deviceComboBoxes, isVisible);
        }

        /// <summary>
        /// Shows all information of given <paramref name="attribute"/>.
        /// If <paramref name="attribute"/> is null,
        /// only available devices will be set to respective combo boxes.
        /// </summary>
        /// <param name="attribute">The attribute to provide info about.</param>
        /// <param name="attributeType">The type of the attribute in case
        /// the <paramref name="attribute"/> isn't defined yet.</param>
        private void FillAttributeRow(Attribute? attribute, AttributeType attributeType)
        {
            // rangeTextBoxes[2] = { min, max }
            TextBox[] rangeTextBoxes =
                this.GetRangeTextBoxes(attributeType.ToString());

            // deviceComboBoxes[2] = { SensorBox, ActorBox }
            ComboBox[] deviceComboBoxes =
                this.GetDeviceComboBoxes(attributeType.ToString());
            Type[] deviceTypes = { typeof(Sensor), typeof(Actor) };
            Item?[] assignedDevices = { attribute?.Sensor, attribute?.Actor };

            // Showing known information:
            // min range + Sensor | max range + Actor
            for (int i = 0; i < 2; i++)
            {
                // Showing range values
                float rangeValue = attribute?.Range[i] ?? 0;
                rangeTextBoxes[i].Text = rangeValue.ToString();

                // In case there's no created devices yet,
                // there's neither any defined attributes.
                // So there's no need to try filling
                // the devices' combo boxes ¯\_(ツ)_/¯
                if (this.AvailableDevices.Count == 0)
                    break;

                IEnumerable<Item> availableDevices =
                    from device in this.AvailableDevices
                    where device.GetType().Equals(deviceTypes[i])
                    select device;
                deviceComboBoxes[i].Items.AddRange(availableDevices.ToArray());

                // If no device is assigned to this attribute,
                // leaving device's selection empty
                if (!(assignedDevices[i] is null))
                    deviceComboBoxes[i].SelectedItem = assignedDevices[i];
            }
        }

        #endregion
        #region Miscellaneous Methods

        /// <summary>
        /// Provides text boxes related to the range of
        /// an attribute with given <paramref name="attributeName"/>.
        /// </summary>
        /// <param name="attributeName">The name of attribute
        /// to access text boxes of.</param>
        /// <returns>A TextBox[min, max] with range's values.</returns>
        private TextBox[] GetRangeTextBoxes(string attributeName)
        {
            TextBox[] rangeTextBoxes = new TextBox[2];

            string[] prefixes = { "Min", "Max" };
            string postfix = "Box";

            string textBoxId = "";
            for (int i = 0; i < prefixes.Length; i++)
            {
                textBoxId = prefixes[i] + attributeName + postfix;
                rangeTextBoxes[i] = this.Controls.Find(textBoxId, false)[0] as TextBox;
            }

            return rangeTextBoxes;
        }
        /// <summary>
        /// Provides combo boxes (drop down menus) that contain
        /// assignable devices for an attribute
        /// with given <paramref name="attributeName"/>.
        /// </summary>
        /// <param name="attributeName">The name of attribute
        /// to access combo boxes of.</param>
        /// <returns>A ComboBox[Sensor, Actor] with related devices.</returns>
        private ComboBox[] GetDeviceComboBoxes(string attributeName)
        {
            ComboBox[] deviceComboBoxes = new ComboBox[2];

            string[] prefixes = { "Sensor", "Actor" };
            string postfix = "ComboBox";

            string comboBoxId = "";
            for (int i = 0; i < prefixes.Length; i++)
            {
                comboBoxId = prefixes[i] + attributeName + postfix;
                deviceComboBoxes[i] = this.Controls.Find(comboBoxId, false)[0] as ComboBox;
            }

            return deviceComboBoxes;
        }

        /// <summary>
        /// Shows or hides text boxes if related check box was selected.
        /// </summary>
        /// <param name="textBoxes">Text boxes to show/hide.</param>
        /// <param name="isVisible">Current state of the check box.</param>
        private void ChangeTextBoxVisibility(TextBox[] textBoxes, bool isVisible)
        {
            foreach (TextBox box in textBoxes)
                if (isVisible)
                    box.Show();
                else
                    box.Hide();
        }
        /// <summary>
        /// Shows or hides combo boxes if related check box was selected.
        /// </summary>
        /// <param name="comboBoxes">Combo boxes to show/hide.</param>
        /// <param name="isVisible">Current state of the check box.</param>
        private void ChangeComboBoxVisibility(ComboBox[] comboBoxes, bool isVisible)
        {
            foreach (ComboBox box in comboBoxes)
                if (isVisible)
                    box.Show();
                else
                    box.Hide();
        }

        #endregion
    }
}