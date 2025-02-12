using Desktop_App.GUI.AttributeControls;
using Desktop_App.GUI.ItemControls;
using Desktop_App.Logic;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;

namespace Desktop_App.GUI
{
    public partial class PropertiesItemScreen : Form
    {
        /// <summary>
        /// An EventHandler to pass all confirmed changes of an item.
        /// </summary>
        public event EventHandler<ItemChangeArgs> ItemModified;
        /// <summary>
        /// An ItemManager to modify existing items.
        /// </summary>
        private ItemManager ItemManager;

        /// <summary>
        /// List of all existing items.
        /// </summary>
        private List<Item> ItemCache;
        /// <summary>
        /// The item this screen is called for.
        /// </summary>
        private Item ReferencedItem;

        #region Setup

        public PropertiesItemScreen(List<Item> itemCache, Item reference)
        {
            InitializeComponent();
            this.ItemManager = new ItemManager();
            this.ItemCache = itemCache;
            this.ReferencedItem = reference;

            // Showing item's basic properties
            this.Text = reference.GetType().ToString() + " Properties";
            this.ItemLabel.Text = reference.GetType().ToString() + "'s " + "Info";
            this.NameTextBox.Text = reference.Name;
            this.DescriptionTextBox.Text = reference.Description;

            // and unique too (=^ω^=)
            UserControl attributesPanel = this.CreatePropertiesControl();
            // Hiding device's assignment clearance button if a plant's selected
            if (attributesPanel is PlantsControl)
                this.AssingmentClearButton.Visible = false;

            // Adding properties' control to the screen
            this.AttributesControlPanel.Controls.Add(attributesPanel);
        }
        /// <summary>
        /// Creates an attributes' panel related to referenced item's type
        /// this screen was created for.
        /// </summary>
        /// <returns>A UserControl element that will modify
        /// item's properties.</returns>
        private UserControl CreatePropertiesControl()
        {
            Item item = this.ReferencedItem;

            // Filtering Sensors and Actors out of cache for PlantsControl
            IEnumerable<Item> deviceSelection =
                from device in this.ItemCache
                where device.GetType() == typeof(Sensor) ||
                      device.GetType() == typeof(Actor)
                select device;
            List<Item> deviceCache = deviceSelection.ToList();

            // Creating an appropriate attributes' control
            Dictionary<Type, UserControl> typeToControl =
                new Dictionary<Type, UserControl>()
                {
                    { typeof(Plant), new PlantsControl(deviceCache, item as Plant) },
                    { typeof(Actor), new ActorsControl(item as Actor) },
                    { typeof(Sensor), new SensorsControl(item as Sensor) }
                };

            UserControl attributesPanel = typeToControl[item.GetType()];
            return attributesPanel;
        }

        #endregion
        #region Buttons' Click Events

        private void ConfirmButton_Click(object sender, EventArgs e)
        {
            // Accessing selected attributes' panel
            UserControl attributesControl =
                this.AttributesControlPanel.Controls[0] as UserControl;

            // Defining the modification method
            Dictionary<Type, Func<Item>> panelToProvider =
                new Dictionary<Type, Func<Item>>()
                {
                    { typeof(PlantsControl), ProvidePlant },
                    { typeof(ActorsControl), ProvideActor },
                    { typeof(SensorsControl), ProvideSensor }
                };
            Func<Item> ProvideModifications =
                panelToProvider[attributesControl.GetType()];

            Item modifiedItem;
            try
            {
                // Getting item's basic properties
                this.ItemManager.ManagedName = this.NameTextBox.Text.Trim() != "" ?
                    this.NameTextBox.Text.Trim() : null;
                this.ItemManager.ManagedDescription = this.DescriptionTextBox.Text != "" ?
                    this.DescriptionTextBox.Text : null;

                // and unique too (=^ω^=)
                modifiedItem = ProvideModifications();

                // Checking, if another item with the same name already exists
                foreach (Item item in this.ItemCache)
                {
                    if (item.Name != modifiedItem.Name ||
                        item.Equals(this.ReferencedItem))
                        continue;

                    string errorMessage = "An item with this name already exists(◑︵◐)";
                    throw new ArgumentException(errorMessage);
                }
            }
            catch (FormatException fe)
            {
                MessageBox.Show("Something's wrong, I can feel it (✖╭╮✖)\n" +
                    $"Error: {fe.Message}");
                return;
            }
            catch (NullReferenceException nre)
            {
                MessageBox.Show("Check your inputs once again ಠ_ಠ\n" +
                    $"Error: {nre.Message}");
                return;
            }
            catch (ArgumentException ae)
            {
                MessageBox.Show("Check your inputs once again ಠ_ಠ\n" +
                    $"Error: {ae.Message}");
                return;
            }

            // Checking whether there were any changes made
            bool isSameItem =
                this.ItemManager.AreEqualItems(this.ReferencedItem, modifiedItem);
            // If so
            if (!isSameItem)
            {
                // Preparing event args
                ItemChangeArgs itemArgs = new ItemChangeArgs();
                // Specifying, if assets have to be renamed
                itemArgs.OldName = this.ReferencedItem.Name != modifiedItem.Name ?
                    this.ReferencedItem.Name : null;
                itemArgs.Status = ChangeStatus.Modified;

                // Noticing changed devices' ports
                this.ItemManager.PortModified += (s, e) => { itemArgs.NewPort = e.NewPort; };
                // Applying changes
                this.ItemManager.ModifyItem(this.ReferencedItem, modifiedItem);

                // Triggering the modification event
                // to pass the changes to the PropertiesButtonsHolder
                this.ItemModified?.Invoke(this, itemArgs);
            }

            this.Close();
        }
        private void DeleteButton_Click(object sender, EventArgs e)
        {
            // Source to this dialog window:
            // https://stackoverflow.com/a/14160150/23515071
            // Asking user to confirm deletion
            DialogResult deleteConfirm =
                MessageBox.Show(
                    "Are you sure you want to delete this device?\n" +
                    "This action cannot be undone.",
                    "Confirm deletion",
                    MessageBoxButtons.YesNo);
            // If refused, do nothing
            if (deleteConfirm == DialogResult.No)
                return;

            // Trigger the modification event otherwise
            // to notify PropertiesButtonsHolder to delete the item
            this.ItemModified?.Invoke(this, new ItemChangeArgs(ChangeStatus.Deleted));
            this.Close();
        }
        private void AssingmentClearButton_Click(object sender, EventArgs e)
        {
            // Source to this dialog window:
            // https://stackoverflow.com/a/14160150/23515071
            // Asking user to confirm clearance
            DialogResult clearConfirm =
                MessageBox.Show(
                    "Are you sure you want to unassign this device from all plants?\n" +
                    "This action cannot be undone.",
                    "Confirm clearance",
                    MessageBoxButtons.YesNo);
            // If refused, do nothing
            if (clearConfirm == DialogResult.No)
                return;

            // Trigger the modification event otherwise
            // to notify PropertiesButtonsHolder to clear device's assignments
            this.ItemModified?.Invoke(this, new ItemChangeArgs(ChangeStatus.Cleared));
        }

        #endregion
        #region Creation/Modification Methods

        /// <summary>
        /// Creates a (modified) plant with properties defined by user.
        /// </summary>
        /// <returns>A new plant out of user inputs.</returns>
        private Item ProvidePlant()
        {
            // Accessing set attributes' panel
            PlantsControl attributePanel =
                this.AttributesControlPanel.Controls[0] as PlantsControl;

            // Getting new attributes out of user's inputs
            Attribute[] attributes = new Attribute[3];
            AttributeType[] attributeNames =
            {
                AttributeType.Moisture,
                AttributeType.Temperature,
                AttributeType.Lighting
            };
            int definedAttributes = 0;
            for (int i = 0; i < 3; i++)
            {
                attributes[i] = attributePanel.GetAttribute(attributeNames[i]);
                // Counting defined attributes
                definedAttributes += attributes[i].Range[0] is null ? 0 : 1;
            }
            // and ensuring a plant has at least one defined
            if (definedAttributes == attributes.Length)
            {
                string errorMessage = "A plant must have at least one attribute " +
                    "to look after (◑︵◐)";
                throw new NullReferenceException(errorMessage);
            }

            // and creating a plant (name and description are set in
            // ConfirmButton_Clickk() listener)
            Plant modifiedPlant = this.ItemManager.CreatePlant(attributes);
            return modifiedPlant;
        }
        /// <summary>
        /// Creates an (modified) actor with properties defined by user.
        /// </summary>
        /// <returns>A new actor out of user inputs.</returns>
        private Item ProvideActor()
        {
            // Accessing set attributes' panel
            ActorsControl attributePanel =
                this.AttributesControlPanel.Controls[0] as ActorsControl;

            // Getting port number
            int modifiedPort = attributePanel.GetModifiedPort();

            // Checking, if a device with the same port already exists
            Dictionary<Type, Func<Item, int>> itemToPortGetter =
                new Dictionary<Type, Func<Item, int>>()
                {
                    { typeof(Sensor), GetSensorPort },
                    { typeof(Actor), GetActorPort }
                };
            foreach (Item item in this.ItemCache)
            {
                // Skipping plants
                if (item is Plant)
                    continue;
                // and the referenced actor
                if (item.Equals(this.ReferencedItem))
                    continue;

                // If device's port doesn't match, skip
                int devicePort = itemToPortGetter[item.GetType()](item);
                if (devicePort != modifiedPort)
                    continue;
                // notify the user otherwise
                string errorMessage = "An item with this port already exists(◑︵◐)";
                throw new ArgumentException(errorMessage);
            }

            // and creating an actor (name and description are set in
            // ConfirmButton_Click() listener)
            Actor modifiedActor = this.ItemManager.CreateActor(modifiedPort);
            return modifiedActor;
        }
        /// <summary>
        /// Creates a (modified) sensor with properties defined by user.
        /// </summary>
        /// <returns>A new sensor out of user inputs.</returns>
        private Item ProvideSensor()
        {
            // Accessing set attributes' panel
            SensorsControl attributePanel =
                this.AttributesControlPanel.Controls[0] as SensorsControl;

            // Getting port number
            int modifiedPort = attributePanel.GetModifiedPort();

            // Checking, if a device with the same port already exists
            Dictionary<Type, Func<Item, int>> itemToPortGetter =
                new Dictionary<Type, Func<Item, int>>()
                {
                    { typeof(Sensor), GetSensorPort },
                    { typeof(Actor), GetActorPort }
                };
            foreach (Item item in this.ItemCache)
            {
                // Skipping plants
                if (item is Plant)
                    continue;
                // and the referenced sensor
                if (item.Equals(this.ReferencedItem))
                    continue;

                // If device's port doesn't match, skip
                int devicePort = itemToPortGetter[item.GetType()](item);
                if (devicePort != modifiedPort)
                    continue;
                // notify the user otherwise
                string errorMessage = "An item with this port already exists(◑︵◐)";
                throw new ArgumentException(errorMessage);
            }
            
            // and creating a sensor (name and description are set in
            // ConfirmButton_Click() listener)
            Sensor modifiedSensor = this.ItemManager.CreateSensor(modifiedPort);
            return modifiedSensor;
        }
        private int GetSensorPort(Item item) { return (item as Sensor).Port; }
        private int GetActorPort(Item item) { return (item as Actor).Port; }
        
        #endregion
    }
}